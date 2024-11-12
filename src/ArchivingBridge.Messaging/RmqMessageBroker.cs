// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.
using System.Text.Json;
using Bosch.Foundation.Messaging.RabbitMQ.Abstraction;
using Bosch.Foundation.Messaging.RabbitMQ.Configuration;
using Bosch.Foundation.Messaging.Shared;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Messaging;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace Bosch.Nexeed.ArchivingBridge.Messaging;

/// <summary>
/// Represents a message broker for initializing messaging components, creating exchanges, and queues.
/// </summary>
public class RmqMessageBroker : IRmqMessageBroker
{

  private readonly IRabbitMqConnector connector;
  private readonly ILogger<IRmqMessageBroker> logger;
  private IConnection currentConnection;
  private readonly Configuration.MessagingConfiguration config;

  /// <summary>
  /// Initializes a new instance of the <see cref="RmqMessageBroker"/> class.
  /// </summary>
  /// <param name="connector">The RabbitMQ connector.</param>
  /// <param name="config">The messaging configuration options.</param>
  /// <param name="logger">The logger.</param>
  public RmqMessageBroker(IRabbitMqConnector connector, IOptions<Configuration.MessagingConfiguration> config, ILogger<IRmqMessageBroker>? logger)
  {
    Console.WriteLine("RmqMessageBroker initialized : constructor called");
    this.connector = connector;
    this.logger = logger;
    this.config = config.Value;
  }

  /// <summary>
  /// Initializes the messaging component.
  /// </summary>
  /// <returns>The result of the initialization.</returns>
  public async Task<MessagingResult> Init()
  {
    var result = new MessagingResult
    {
      IsSuccessful = true,
      ErrorMessage = ""
    };

    logger.LogInformation("Initializing messaging component");

    logger.LogInformation("Creating exchanges");
    var brokerExchangeResponse = await CreateExchanges();
    if (!brokerExchangeResponse.IsSuccessful)
    {
      result.ErrorMessage += "Failure creating exchanges: " + brokerExchangeResponse.ErrorMessage + ". ";
      result.IsSuccessful = false;
    }
    else
    {
      logger.LogInformation("Exchanges created successfully");
    }

    logger.LogInformation("Creating queues");
    var brokerQueueResponse = await CreateQueues();
    if (!brokerQueueResponse.IsSuccessful)
    {
      result.ErrorMessage += "Failure creating queues: " + brokerQueueResponse.ErrorMessage + ". ";
      result.IsSuccessful = false;
    }
    else
    {
      logger.LogInformation("Queues created successfully");
    }

    if (result.IsSuccessful)
    {
      logger.LogInformation("Messaging initialized successfully");
    }
    else
    {
      logger.LogError("Messaging initialization failed: " + result.ErrorMessage);
    }

    return result;
  }
  /// <summary>
  /// this is to create queue
  /// </summary>
  /// <returns></returns>
  private async Task<MessagingResult> CreateQueues()
  {
    var result = new MessagingResult
    {
      IsSuccessful = true,
      ErrorMessage = ""
    };

    var tasks = config.Queues?.Select(queue => CreateQueue(queue));
    var results = await Task.WhenAll(tasks);

    results.ToList().ForEach(partialResult =>
    {
      if (!partialResult.IsSuccessful)
      {
        result.IsSuccessful = false;
        result.ErrorMessage += partialResult.Payload + ": " + partialResult.ErrorMessage + ";";
      }
    });

    return result;
  }

  /// <summary>
  /// this is to create queue
  /// </summary>
  /// <param name="queue"></param>
  /// <returns></returns>
  private async Task<MessaginResultWithPayload> CreateQueue(RmqQueue queue)
  {
    var result = new MessaginResultWithPayload();
    result.Payload = queue.Name;

    try
    {
      logger.LogInformation("Creating queue " + queue.Name);
      var connection = await GetConnection();
      if (connection == null)
        return new MessaginResultWithPayload();
      using (var channel = connection.CreateModel())
      {
        IDictionary<string, object> arguments = new Dictionary<string, object>
        {
          { "x-queue-type", "classic" }
        };

        channel.QueueDeclare(
            queue.Name,
            queue.IsDurable,
            queue.IsExclusive,
            queue.AutoDelete,
            arguments);

        foreach (var binding in queue.BindToExchanges)
        {
          if (binding.RoutingKeys == null || !binding.RoutingKeys.Any())
          {
            channel.QueueBind(queue.Name, binding.Name, string.Empty, binding.Arguments);
          }
          else
          {
            foreach (var routingKey in binding.RoutingKeys)
            {
              channel.QueueBind(queue.Name, binding.Name, routingKey, binding.Arguments);
            }
          }
        }

        result.IsSuccessful = true;
        logger.LogDebug("Queue " + queue.Name + " created successfully");
      }
    }
    catch (Exception ex)
    {
      result.IsSuccessful = false;
      result.ErrorMessage = "Exception occurred while creating queue: " + ex.Message;
      logger.LogError(ex, $"Failure creating queue  {queue.Name} : ", result.ErrorMessage);
    }

    return result;
  }
  /// <summary>
  /// this is to create exchange
  /// </summary>
  /// <returns></returns>
  private async Task<MessagingResult> CreateExchanges()
  {
    try
    {
      logger.LogInformation("create exchange called");
      var result = new MessagingResult
      {
        IsSuccessful = true,
        ErrorMessage = ""
      };
      logger.LogInformation("create exchange called - exchange name : " + JsonSerializer.Serialize(config.Publisher.Exchange));
      var resultPub = await CreatePublisher(config.Publisher.Exchange);
      logger.LogInformation("resultPub : " + JsonSerializer.Serialize(resultPub));
      var tasks = config.Exchanges?.Select(CreateExchange);
      var results = await Task.WhenAll(tasks);
      results = results.Append(resultPub).ToArray();

      results.ToList().ForEach(partialResult =>
      {
        if (!partialResult.IsSuccessful)
        {
          result.IsSuccessful = false;
          result.ErrorMessage += partialResult.Payload + ": " + partialResult.ErrorMessage + ";";
        }
      });

      return result;
    }
    catch (Exception ex)
    {
      logger.LogError(ex, "Error in CreateExchanges");
      return new MessagingResult
      {
        IsSuccessful = false,
        ErrorMessage = "Error in CreateExchanges"
      };
    }
  }
  /// <summary>
  /// this is to create exchange
  /// </summary>
  /// <param name="exchange"></param>
  /// <returns></returns>
  private async Task<MessaginResultWithPayload> CreateExchange(Exchange exchange)
  {
    var result = new MessaginResultWithPayload();
    result.Payload = exchange.Name;

    try
    {
      logger.LogInformation("Creating exchange :" + exchange.Name);
      var connection = await GetConnection();
      if (connection == null)
        return new MessaginResultWithPayload();

      using (var channel = connection.CreateModel())
      {
        channel.ExchangeDeclare(exchange.Name, exchange.Type.ToLower(), exchange.IsDurable, exchange.AutoDelete);
        foreach (var binding in exchange.BindToExchanges)
        {
          logger.LogInformation("BindToExchanges :" + JsonSerializer.Serialize(binding));
          if (binding.RoutingKeys == null || !binding.RoutingKeys.Any())
          {
            logger.LogDebug("routingKey is empty");
            channel.ExchangeBind(exchange.Name, binding.Name, string.Empty, binding.Arguments);
          }
          else
          {
            foreach (var routingKey in binding.RoutingKeys)
            {
              logger.LogInformation("routingKey :" + routingKey);
              channel.ExchangeBind(exchange.Name, binding.Name, routingKey, binding.Arguments);
            }
          }
        }

        result.IsSuccessful = true;
        logger.LogInformation("Exchange " + exchange.Name + " created successfully");
      }
    }
    catch (Exception ex)
    {
      result.IsSuccessful = false;
      result.ErrorMessage = "Exception occured while creating exchanges: " + ex.Message;
      logger.LogError(ex, "Failure creating exchange" + exchange.Name + ": " + result.ErrorMessage);
    }

    return result;
  }
  /// <summary>
  /// this is to create Publisher
  /// </summary>
  /// <param name="exchange"></param>
  /// <returns></returns>
  private async Task<MessaginResultWithPayload> CreatePublisher(ExchangeConfiguration exchange)
  {
    var result = new MessaginResultWithPayload();
    result.Payload = exchange.Name;

    try
    {
      logger.LogInformation($"Creating publisher {exchange.Name}");
      var connection = await GetConnection();
      if (connection == null)
        return new MessaginResultWithPayload();

      logger.LogInformation($"Creating publisher connection :  {connection}");
      using (var channel = connection.CreateModel())
      {
        channel.ExchangeDeclare(exchange.Name, exchange.Type.ToString().ToLower(), exchange.Durable, exchange.AutoDelete);

        result.IsSuccessful = true;
        logger.LogInformation($" Publisher Exchange {exchange.Name} created successfully");
      }
    }
    catch (Exception ex)
    {
      result.IsSuccessful = false;
      result.ErrorMessage = "Exception occurred while creating Publisher: " + ex.Message;
      logger.LogError(ex, $"Failure creating Publisher {exchange.Name}: {result.ErrorMessage}");
    }

    return result;
  }

  /// <summary>
  /// Gets the connection to the message broker.
  /// </summary>
  /// <returns>The connection to the message broker.</returns>
  public async Task<IConnection> GetConnection()
  {
    try
    {
      if (currentConnection != null && currentConnection.IsOpen)
      {
        logger.LogInformation("currentConnection is open");
        return currentConnection;
      }

      logger.LogInformation("Acquiring message connection");

      var retry = 0;
      var connectResult = await connector.ConnectAsync();
      logger.LogInformation("connectResult.Successful : " + connectResult.Successful);
      while (connectResult.Successful != true && retry < 5)
      {
        var failureMessage = "Error occurred while connecting to broker";
        if (connectResult is OperationErrorResult connectionFailureResult)
        {
          failureMessage += ": " + connectionFailureResult.Message;
        }

        logger.LogError(failureMessage);
        retry++;
      }
      logger.LogInformation("connector : " + JsonSerializer.Serialize(connector));
      currentConnection = connector.Connection;
      logger.LogInformation("currentConnection : " + JsonSerializer.Serialize(currentConnection));
      if (currentConnection != null && currentConnection.IsOpen)
      {
        logger.LogInformation("Messaging connection acquired successful");
      }
      else
      {
        logger.LogError("Failure acquiring messaging connection");
      }

      return currentConnection;
    }
    catch (Exception ex)
    {
      logger.LogError(ex, "Error in GetConnection Failure acquiring messaging connection");
    }
    return null;

  }
}

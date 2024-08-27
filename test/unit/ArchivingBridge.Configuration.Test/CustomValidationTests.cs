using System.ComponentModel.DataAnnotations;
using Bosch.Nexeed.ArchivingBridge.Validation;
using Bosch.Nexeed.ArchivingBridge.Validation.CustomValidations;

namespace ArchivingBridge.Configuration.Validation.Tests
{
  [TestClass]
  public class StringComparisonAttributeTests
  {
    // Derived class to expose the protected IsValid method
    public class TestableStringComparisonAttribute : StringComparisonAttribute
    {
      public TestableStringComparisonAttribute(string comparisonValue, StringComparisonType comparisonType)
          : base(comparisonValue, comparisonType)
      {
      }

      public ValidationResult IsValidPublic(object value, ValidationContext validationContext)
      {
        return IsValid(value, validationContext);
      }
    }
    [TestMethod]
    public void Validate_Equal_ValidCase()
    {
      var attribute = new TestableStringComparisonAttribute("TestValue", StringComparisonType.Equal);
      var context = new ValidationContext(new object());
      var result = attribute.IsValidPublic("TestValue", context);
      Assert.IsNull(result, "Expected validation to pass for Equal when values match.");
    }

    [TestMethod]
    public void Validate_Equal_InvalidCase()
    {
      var attribute = new TestableStringComparisonAttribute("TestValue", StringComparisonType.Equal);
      var context = new ValidationContext(new object());
      var result = attribute.IsValidPublic("DifferentValue", context);
      Assert.IsNotNull(result, "Expected validation to fail for Equal when values do not match.");
    }

    [TestMethod]
    public void Validate_NotEqual_ValidCase()
    {
      var attribute = new TestableStringComparisonAttribute("TestValue", StringComparisonType.NotEqual);
      var context = new ValidationContext(new object());
      var result = attribute.IsValidPublic("DifferentValue", context);
      Assert.IsNull(result, "Expected validation to pass for NotEqual when values do not match.");
    }

    [TestMethod]
    public void Validate_NotEqual_InvalidCase()
    {
      var attribute = new TestableStringComparisonAttribute("TestValue", StringComparisonType.NotEqual);
      var context = new ValidationContext(new object());
      var result = attribute.IsValidPublic("TestValue", context);
      Assert.IsNotNull(result, "Expected validation to fail for NotEqual when values match.");
    }

    [TestMethod]
    public void Validate_Contains_ValidCase()
    {
      var attribute = new TestableStringComparisonAttribute("Test", StringComparisonType.Contains);
      var context = new ValidationContext(new object());
      var result = attribute.IsValidPublic("MyTestValue", context);
      Assert.IsNull(result, "Expected validation to pass for Contains when value contains the specified string.");
    }

    [TestMethod]
    public void Validate_Contains_InvalidCase()
    {
      var attribute = new TestableStringComparisonAttribute("Test", StringComparisonType.Contains);
      var context = new ValidationContext(new object());
      var result = attribute.IsValidPublic("MyValue", context);
      Assert.IsNotNull(result, "Expected validation to fail for Contains when value does not contain the specified string.");
    }

    [TestMethod]
    public void Validate_NotContains_ValidCase()
    {
      var attribute = new TestableStringComparisonAttribute("Test", StringComparisonType.NotContains);
      var context = new ValidationContext(new object());
      var result = attribute.IsValidPublic("MyValue", context);
      Assert.IsNull(result, "Expected validation to pass for NotContains when value does not contain the specified string.");
    }

    [TestMethod]
    public void Validate_NotContains_InvalidCase()
    {
      var attribute = new TestableStringComparisonAttribute("Test", StringComparisonType.NotContains);
      var context = new ValidationContext(new object());
      var result = attribute.IsValidPublic("MyTestValue", context);
      Assert.IsNotNull(result, "Expected validation to fail for NotContains when value contains the specified string.");
    }

    [TestMethod]
    public void Validate_StartsWith_ValidCase()
    {
      var attribute = new TestableStringComparisonAttribute("Test", StringComparisonType.StartsWith);
      var context = new ValidationContext(new object());
      var result = attribute.IsValidPublic("TestValue", context);
      Assert.IsNull(result, "Expected validation to pass for StartsWith when value starts with the specified string.");
    }

    [TestMethod]
    public void Validate_StartsWith_InvalidCase()
    {
      var attribute = new TestableStringComparisonAttribute("Test", StringComparisonType.StartsWith);
      var context = new ValidationContext(new object());
      var result = attribute.IsValidPublic("ValueTest", context);
      Assert.IsNotNull(result, "Expected validation to fail for StartsWith when value does not start with the specified string.");
    }

    [TestMethod]
    public void Validate_EndsWith_ValidCase()
    {
      var attribute = new TestableStringComparisonAttribute("Value", StringComparisonType.EndsWith);
      var context = new ValidationContext(new object());
      var result = attribute.IsValidPublic("TestValue", context);
      Assert.IsNull(result, "Expected validation to pass for EndsWith when value ends with the specified string.");
    }

    [TestMethod]
    public void Validate_EndsWith_InvalidCase()
    {
      var attribute = new TestableStringComparisonAttribute("Value", StringComparisonType.EndsWith);
      var context = new ValidationContext(new object());
      var result = attribute.IsValidPublic("ValueTest", context);
      Assert.IsNotNull(result, "Expected validation to fail for EndsWith when value does not end with the specified string.");
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Validate_InvalidComparisonType_ThrowsArgumentException()
    {
      var attribute = new TestableStringComparisonAttribute("TestValue", (StringComparisonType)999); // Invalid comparison type
      attribute.IsValidPublic("TestValue", new ValidationContext(new object()));
    }
  }

  [TestClass]
  public class ValidateDictionaryCountAttributeTests
  {
    // Subclass to expose the protected IsValid method
    public class TestableValidateDictionaryCountAttribute : ValidateDictionaryCountAttribute
    {
      public TestableValidateDictionaryCountAttribute(int maxCount) : base(maxCount)
      {
      }

      public ValidationResult IsValidPublic(object? value, ValidationContext validationContext)
      {
        return IsValid(value, validationContext);
      }
    }

    [TestMethod]
    public void DictionaryWithItemCountLessThanMax_ShouldPassValidation()
    {
      // Arrange
      var attribute = new TestableValidateDictionaryCountAttribute(5);
      var dictionary = new Dictionary<string, string>
            {
                { "key1", "value1" },
                { "key2", "value2" },
                { "key3", "value3" }
            };
      var context = new ValidationContext(dictionary);

      // Act
      var result = attribute.IsValidPublic(dictionary, context);

      // Assert
      Assert.AreEqual(ValidationResult.Success, result, "Expected validation to pass for dictionary with item count less than max.");
    }

    [TestMethod]
    public void DictionaryWithItemCountEqualToMax_ShouldPassValidation()
    {
      // Arrange
      var attribute = new TestableValidateDictionaryCountAttribute(3);
      var dictionary = new Dictionary<string, string>
            {
                { "key1", "value1" },
                { "key2", "value2" },
                { "key3", "value3" }
            };
      var context = new ValidationContext(dictionary);

      // Act
      var result = attribute.IsValidPublic(dictionary, context);

      // Assert
      Assert.AreEqual(ValidationResult.Success, result, "Expected validation to pass for dictionary with item count equal to max.");
    }

    [TestMethod]
    public void DictionaryWithItemCountGreaterThanMax_ShouldFailValidation()
    {
      // Arrange
      var attribute = new TestableValidateDictionaryCountAttribute(2);
      var dictionary = new Dictionary<string, string>
            {
                { "key1", "value1" },
                { "key2", "value2" },
                { "key3", "value3" }
            };
      var context = new ValidationContext(dictionary);

      // Act
      var result = attribute.IsValidPublic(dictionary, context);

      // Assert
      Assert.IsNotNull(result, "Expected validation to fail for dictionary with item count greater than max.");
    }

    [TestMethod]
    public void NullValue_ShouldPassValidation()
    {
      // Arrange
      var attribute = new TestableValidateDictionaryCountAttribute(3);
      var context = new ValidationContext(new object());

      // Act
      var result = attribute.IsValidPublic(null, context);

      // Assert
      Assert.AreEqual(ValidationResult.Success, result, "Expected validation to pass for null value.");
    }

    [TestMethod]
    public void NonDictionaryValue_ShouldPassValidation()
    {
      // Arrange
      var attribute = new TestableValidateDictionaryCountAttribute(3);
      var nonDictionaryValue = new List<string> { "value1", "value2" };
      var context = new ValidationContext(nonDictionaryValue);

      // Act
      var result = attribute.IsValidPublic(nonDictionaryValue, context);

      // Assert
      Assert.AreEqual(ValidationResult.Success, result, "Expected validation to pass for non-dictionary value.");
    }
  }


  [TestClass]
  public class ValidateDictionaryLengthAttributeTests
  {
    // Subclass to expose the protected IsValid method
    public class TestableValidateDictionaryLengthAttribute : ValidateDictionaryLengthAttribute
    {
      public TestableValidateDictionaryLengthAttribute(int maxLength) : base(maxLength)
      {
      }

      public ValidationResult IsValidPublic(object? value, ValidationContext validationContext)
      {
        return IsValid(value, validationContext);
      }
    }
    [TestMethod]
    public void DictionaryWithTotalLengthLessThanMax_ShouldPassValidation()
    {
      // Arrange
      var attribute = new TestableValidateDictionaryLengthAttribute(50);
      var dictionary = new Dictionary<string, string>
            {
                { "key1", "value1" },
                { "key2", "value2" }
            };
      var context = new ValidationContext(dictionary);

      // Act
      var result = attribute.IsValidPublic(dictionary, context);

      // Assert
      Assert.AreEqual(ValidationResult.Success, result, "Expected validation to pass for dictionary with total length less than max.");
    }

    [TestMethod]
    public void DictionaryWithTotalLengthEqualToMax_ShouldPassValidation()
    {
      // Arrange
      var attribute = new TestableValidateDictionaryLengthAttribute(50);
      var dictionary = new Dictionary<string, string>
            {
                { "key1", "value1" },
                { "key2", "value2" }
            };
      var context = new ValidationContext(dictionary);

      // Act
      var result = attribute.IsValidPublic(dictionary, context);

      // Assert
      Assert.AreEqual(ValidationResult.Success, result, "Expected validation to pass for dictionary with total length equal to max.");
    }

    [TestMethod]
    public void DictionaryWithTotalLengthGreaterThanMax_ShouldFailValidation()
    {
      // Arrange
      var attribute = new TestableValidateDictionaryLengthAttribute(10);
      var dictionary = new Dictionary<string, string>
            {
                { "key1", "verylongvalue1" }
            };
      var context = new ValidationContext(dictionary);

      // Act
      var result = attribute.IsValidPublic(dictionary, context);

      // Assert
      Assert.IsNotNull(result, "Expected validation to fail for dictionary with total length greater than max.");
    }

    [TestMethod]
    public void NullValue_ShouldPassValidation()
    {
      // Arrange
      var attribute = new TestableValidateDictionaryLengthAttribute(10);
      var context = new ValidationContext(new object());

      // Act
      var result = attribute.IsValidPublic(null, context);

      // Assert
      Assert.AreEqual(ValidationResult.Success, result, "Expected validation to pass for null value.");
    }

    [TestMethod]
    public void NonDictionaryValue_ShouldPassValidation()
    {
      // Arrange
      var attribute = new TestableValidateDictionaryLengthAttribute(10);
      var nonDictionaryValue = "This is a test string.";
      var context = new ValidationContext(nonDictionaryValue);

      // Act
      var result = attribute.IsValidPublic(nonDictionaryValue, context);

      // Assert
      Assert.AreEqual(ValidationResult.Success, result, "Expected validation to pass for non-dictionary value.");
    }
  }


  [TestClass]
  public class ValidateIfPresentAttributeTests
  {
    public class TestableValidateIfPresentAttribute : ValidateIfPresentAttribute
    {
      public TestableValidateIfPresentAttribute(string properyName) : base(properyName)
      {
      }

      public ValidationResult IsValidPublic(object? value, ValidationContext validationContext)
      {
        return IsValid(value, validationContext);
      }
    }
    [TestMethod]
    public void IsValid_ShouldReturnSuccess_WhenPropertyIsPresentAndNonEmptyDictionary()
    {
      // Arrange
      var jsonString = "{\"MyDictionary\": {\"key1\": \"value1\"}}";
      var attribute = new TestableValidateIfPresentAttribute("MyDictionary");
      var model = new MyModel
      {
        MyDictionary = new Dictionary<string, string> { { "key1", "value1" } }
      };
      var validationContext = new ValidationContext(model, serviceProvider: null, items: new Dictionary<object, object>
            {
                { "JsonString", jsonString }
            });

      // Act
      var result = attribute.IsValidPublic(model.MyDictionary, validationContext);

      // Assert
      Assert.AreEqual(ValidationResult.Success, result);
    }

    [TestMethod]
    public void IsValid_ShouldReturnError_WhenPropertyIsPresentAndEmptyDictionary()
    {
      // Arrange
      var jsonString = "{\"MyDictionary\": {}}";
      var attribute = new TestableValidateIfPresentAttribute("MyDictionary");
      var model = new MyModel
      {
        MyDictionary = new Dictionary<string, string>()
      };
      var validationContext = new ValidationContext(model, serviceProvider: null, items: new Dictionary<object, object>
            {
                { "JsonString", jsonString }
            });

      // Act
      var result = attribute.IsValidPublic(model.MyDictionary, validationContext);

      // Assert
      Assert.AreEqual(new ValidationResult("MyDictionary must be a non-empty dictionary if present in the request."), result);
    }

    [TestMethod]
    public void IsValid_ShouldReturnError_WhenPropertyIsPresentAndValueIsNotDictionary()
    {
      // Arrange
      var jsonString = "{\"MyDictionary\": {\"key1\": \"value1\"}}";
      var attribute = new TestableValidateIfPresentAttribute("MyDictionary");
      var model = new MyModel
      {
        MyDictionary = "Not a dictionary" // Wrong type
      };
      var validationContext = new ValidationContext(model, serviceProvider: null, items: new Dictionary<object, object>
            {
                { "JsonString", jsonString }
            });

      // Act
      var result = attribute.IsValidPublic(model.MyDictionary, validationContext);

      // Assert
      Assert.AreEqual(new ValidationResult("MyDictionary must be a non-empty dictionary if present in the request."), result);
    }

    [TestMethod]
    public void IsValid_ShouldReturnSuccess_WhenPropertyIsNotPresent()
    {
      // Arrange
      var jsonString = "{\"OtherProperty\": {\"key1\": \"value1\"}}";
      var attribute = new TestableValidateIfPresentAttribute("MyDictionary");
      var model = new MyModel
      {
        MyDictionary = new Dictionary<string, string>()
      };
      var validationContext = new ValidationContext(model, serviceProvider: null, items: new Dictionary<object, object>
            {
                { "JsonString", jsonString }
            });

      // Act
      var result = attribute.IsValidPublic(model.MyDictionary, validationContext);

      // Assert
      Assert.AreEqual(ValidationResult.Success, result);
    }

    [TestMethod]
    public void IsValid_ShouldReturnError_WhenJsonStringIsNull()
    {
      // Arrange
      var attribute = new TestableValidateIfPresentAttribute("MyDictionary");
      var model = new MyModel
      {
        MyDictionary = new Dictionary<string, string>()
      };
      var validationContext = new ValidationContext(model, serviceProvider: null, items: new Dictionary<object, object>
            {
                { "JsonString", null }
            });

      // Act
      var result = attribute.IsValidPublic(model.MyDictionary, validationContext);

      // Assert
      Assert.AreEqual(new ValidationResult("Invalid input. Please check the request and try again."), result);
    }

    public class MyModel
    {
      public object MyDictionary { get; set; } // For testing purposes
    }
  }

}

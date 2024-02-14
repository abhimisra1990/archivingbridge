# Introduction 
TODO: Give a short introduction of your project. Let this section explain the objectives or the motivation behind this project. 

# Getting Started
TODO: Guide users through getting your code up and running on their own system. In this section you can talk about:
1.	Installation process
2.	Software dependencies
3.	Latest releases
4.	API references

# Build and Test
TODO: Describe and show how to build your code and run the tests. 

# Contribute
TODO: Explain how other users and developers can contribute to make your code better. 

If you want to learn more about creating good readme files then refer the following [guidelines](https://docs.microsoft.com/en-us/azure/devops/repos/git/create-a-readme?view=azure-devops). You can also seek inspiration from the below readme files:
- [ASP.NET Core](https://github.com/aspnet/Home)
- [Visual Studio Code](https://github.com/Microsoft/vscode)
- [Chakra Core](https://github.com/Microsoft/ChakraCore)


# How to add a new table with table space

Please note, that EF Core not support at the moment tablespaces. So at the moment the Oracle Migration must be done manually for create the table.


1. At first you must add a new migration  for QDAB-database

```
Add-Migration -Name InitialCreate -Context OracleDbContext -Project Bosch.Nexeed.QDAB.EfPersistenceAdapter -StartupProject Bosch.Nexeed.QDArchivingBridge -OutputDir Migrations/Oracle
```

or for QuartzSchedulingAdapter

```
Add-Migration InitalQuartz -Context OracleQuartzDbContext -OutputDir Jobstore/Migrations/Oracle
```

For Microsoft SqlServer Migrations you are finished with the creation of the migration you not must modify this one.


2. Update the migration for tableCreation

```
StringBuilder tableSqlBuilder = new StringBuilder();
tableSqlBuilder.Append("Create table " + Locks.TableName + " (\r\n" +
						" SCHED_NAME             NVARCHAR2(120) not null,\r\n" +
						" LOCK_NAME              NVARCHAR2(40) not null");
tableSqlBuilder.Append(")");
tableSqlBuilder.AppendTableSpace();
```

You can use the StringBuilderExtension AppenTableSpace for add the current configured tablespace.
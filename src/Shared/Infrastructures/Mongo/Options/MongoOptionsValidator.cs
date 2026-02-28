using Microsoft.Extensions.Options;

namespace WalletPlatform.Shared.Infrastructures.Mongo.Options;

internal sealed class MongoOptionsValidator : IValidateOptions<MongoOptions>
{
    public ValidateOptionsResult Validate(string? name, MongoOptions options)
    {
        if (options is null)
        {
            return ValidateOptionsResult.Fail("Mongo options are not configured.");
        }

        if (string.IsNullOrWhiteSpace(options.DatabaseName))
        {
            return ValidateOptionsResult.Fail("Mongo:DatabaseName must be specified.");
        }

        if (options.Pool.MaxConnectionPoolSize <= 0)
        {
            return ValidateOptionsResult.Fail("Mongo:Pool:MaxConnectionPoolSize must be greater than zero.");
        }

        if (options.Pool.MinConnectionPoolSize < 0)
        {
            return ValidateOptionsResult.Fail("Mongo:Pool:MinConnectionPoolSize must be non-negative.");
        }

        if (options.Pool.MinConnectionPoolSize > options.Pool.MaxConnectionPoolSize)
        {
            return ValidateOptionsResult.Fail("Mongo:Pool:MinConnectionPoolSize must be <= MaxConnectionPoolSize.");
        }

        if (options.Timeouts.ConnectTimeoutMs <= 0 ||
            options.Timeouts.ServerSelectionTimeoutMs <= 0 ||
            options.Timeouts.SocketTimeoutMs <= 0 ||
            options.Timeouts.WaitQueueTimeoutMs <= 0)
        {
            return ValidateOptionsResult.Fail("Mongo:Timeouts values must be greater than zero.");
        }

        if (options.WriteCoordinator.ChannelCapacity <= 0)
        {
            return ValidateOptionsResult.Fail("Mongo:WriteCoordinator:ChannelCapacity must be greater than zero.");
        }

        if (options.WriteCoordinator.BatchSize <= 0)
        {
            return ValidateOptionsResult.Fail("Mongo:WriteCoordinator:BatchSize must be greater than zero.");
        }

        if (options.WriteCoordinator.FlushIntervalMs <= 0)
        {
            return ValidateOptionsResult.Fail("Mongo:WriteCoordinator:FlushIntervalMs must be greater than zero.");
        }

        if (options.WriteCoordinator.MaxCollectionParallelism <= 0)
        {
            return ValidateOptionsResult.Fail("Mongo:WriteCoordinator:MaxCollectionParallelism must be greater than zero.");
        }

        if (string.IsNullOrWhiteSpace(options.Migrations.MigrationsCollectionName))
        {
            return ValidateOptionsResult.Fail("Mongo:Migrations:MigrationsCollectionName must be specified.");
        }

        if (string.IsNullOrWhiteSpace(options.Migrations.LockCollectionName))
        {
            return ValidateOptionsResult.Fail("Mongo:Migrations:LockCollectionName must be specified.");
        }

        if (options.Migrations.LockTtlSeconds <= 0)
        {
            return ValidateOptionsResult.Fail("Mongo:Migrations:LockTtlSeconds must be greater than zero.");
        }

        return ValidateOptionsResult.Success;
    }
}

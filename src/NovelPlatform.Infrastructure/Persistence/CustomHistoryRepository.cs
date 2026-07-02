using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace NovelPlatform.Infrastructure.Persistence
{
    public class CustomHistoryRepository : HistoryRepository
    {
        public CustomHistoryRepository(HistoryRepositoryDependencies dependencies)
            : base(dependencies)
        {
        }

        public override LockReleaseBehavior LockReleaseBehavior => LockReleaseBehavior.Explicit;

        protected override string ExistsSql
        {
            get
            {
                var stringTypeMapping = Dependencies.TypeMappingSource.GetMapping(typeof(string));
                return $@"
                    SELECT 1 FROM INFORMATION_SCHEMA.TABLES 
                    WHERE TABLE_SCHEMA = DATABASE() AND 
                    TABLE_NAME = {stringTypeMapping.GenerateSqlLiteral(TableName)};";
            }
        }

        protected override bool InterpretExistsResult(object? value) => value != DBNull.Value && value != null;

        public override string GetCreateScript()
        {
            return $@"
                CREATE TABLE {SqlGenerationHelper.DelimitIdentifier(TableName, TableSchema)} (
                    {SqlGenerationHelper.DelimitIdentifier(MigrationIdColumnName)} varchar(150) NOT NULL,
                    {SqlGenerationHelper.DelimitIdentifier(ProductVersionColumnName)} varchar(32) NOT NULL,
                    PRIMARY KEY ({SqlGenerationHelper.DelimitIdentifier(MigrationIdColumnName)})
                );";
        }

        public override string GetCreateIfNotExistsScript()
        {
            return $@"
                CREATE TABLE IF NOT EXISTS {SqlGenerationHelper.DelimitIdentifier(TableName, TableSchema)} (
                    {SqlGenerationHelper.DelimitIdentifier(MigrationIdColumnName)} varchar(150) NOT NULL,
                    {SqlGenerationHelper.DelimitIdentifier(ProductVersionColumnName)} varchar(32) NOT NULL,
                    PRIMARY KEY ({SqlGenerationHelper.DelimitIdentifier(MigrationIdColumnName)})
                );";
        }

        public override string GetBeginIfNotExistsScript(string migrationId)
        {
            throw new NotSupportedException("MySQL does not support this.");
        }

        public override string GetBeginIfExistsScript(string migrationId)
        {
            throw new NotSupportedException("MySQL does not support this.");
        }

        public override string GetEndIfScript()
        {
            throw new NotSupportedException("MySQL does not support this.");
        }

        public override IMigrationsDatabaseLock AcquireDatabaseLock()
        {
            return new NoOpMigrationLock(this);
        }

        public override Task<IMigrationsDatabaseLock> AcquireDatabaseLockAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IMigrationsDatabaseLock>(new NoOpMigrationLock(this));
        }
    }

    public class NoOpMigrationLock : IMigrationsDatabaseLock
    {
        public IHistoryRepository HistoryRepository { get; }

        public NoOpMigrationLock(IHistoryRepository historyRepository)
        {
            HistoryRepository = historyRepository;
        }

        public void Dispose() { }
        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }
}

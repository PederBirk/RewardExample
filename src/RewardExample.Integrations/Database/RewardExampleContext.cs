using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using RewardExample.Integrations.Database.Entities;

namespace RewardExample.Integrations.Database;

public class RewardExampleContext : DbContext
{
    internal DbSet<AccountEntity> Accounts { get; set; }
    internal DbSet<FlightEntity> Flights { get; set; }
    internal DbSet<TransactionEntity> Transactions { get; set; }
}
namespace TrafficPenalty.Persistence.Seeder;

public class SeederStarter : ISeederStarter
{
    private readonly ClaimSeeder _claimSeeder;

    public SeederStarter(ClaimSeeder claimSeeder)
    {
        _claimSeeder = claimSeeder;
    }

    public async Task StartAsync()
    {
        await _claimSeeder.SeedAsync();
    }
}

using System.Text.Json;

namespace F1Api.Services;

public class OpenF1Service
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<OpenF1Service> _logger;
    private const string BaseUrl = "https://api.openf1.org/v1";

    public OpenF1Service(HttpClient httpClient, ILogger<OpenF1Service> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<List<LapTimeDto>> GetLatestLapTimesAsync()
    {
        try {
            // Get latest session
            var sessionsResponse = await _httpClient.GetAsync($"{BaseUrl}/sessions?session_name=Race&year=2025&country_name=England");
            sessionsResponse.EnsureSuccessStatusCode();
            
            var sessionsJson = await sessionsResponse.Content.ReadAsStringAsync();
            var sessions = JsonSerializer.Deserialize<List<SessionDto>>(sessionsJson, new JsonSerializerOptions 
            { 
                PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower 
            });

            if (sessions == null || !sessions.Any())
            {
                return GenerateMockLapTimes();
            }

            var latestSession = sessions.OrderByDescending(s => s.DateStart).First();
            
            // Get lap times for the latest session
            var lapTimesResponse = await _httpClient.GetAsync($"{BaseUrl}/laps?session_key={latestSession.SessionKey}&lap_number=1");
            lapTimesResponse.EnsureSuccessStatusCode();
            
            var lapTimesJson = await lapTimesResponse.Content.ReadAsStringAsync();
            var laps = JsonSerializer.Deserialize<List<LapDto>>(lapTimesJson, new JsonSerializerOptions 
            { 
                PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower 
            });

            if (laps == null || !laps.Any())
            {
                return GenerateMockLapTimes();
            }

            return laps.Where(l => l.LapDuration != null)
                      .OrderBy(l => l.LapDuration)
                      .Take(10)
                      .Select((l, index) => new LapTimeDto
                      {
                          DriverName = GetDriverName(l.DriverNumber),
                          Team = GetTeamName(l.DriverNumber),
                          LapTime = (int)(l.LapDuration * 1000), // Convert to milliseconds
                          Session = latestSession.SessionName ?? "Race"
                      })
                      .ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch lap times from OpenF1 API");
            return GenerateMockLapTimes();
        }
    }

    private List<LapTimeDto> GenerateMockLapTimes()
    {
        var random = new Random();
        var drivers = new[]
        {
            ("Max Verstappen", "Red Bull Racing"),
            ("Charles Leclerc", "Ferrari"),
            ("Lewis Hamilton", "Mercedes"),
            ("George Russell", "Mercedes"),
            ("Carlos Sainz", "Ferrari"),
            ("Sergio Perez", "Red Bull Racing"),
            ("Lando Norris", "McLaren"),
            ("Oscar Piastri", "McLaren")
        };

        return drivers.Select((driver, index) => new LapTimeDto
        {
            DriverName = driver.Item1,
            Team = driver.Item2,
            LapTime = 75000 + random.Next(0, 3000), // 1:15.000 + random milliseconds
            Session = "Practice 1"
        })
        .OrderBy(l => l.LapTime)
        .ToList();
    }

    private string GetDriverName(int driverNumber) => driverNumber switch
    {
        1 => "Max Verstappen",
        16 => "Charles Leclerc",
        44 => "Lewis Hamilton",
        63 => "George Russell",
        55 => "Carlos Sainz",
        11 => "Sergio Perez",
        4 => "Lando Norris",
        81 => "Oscar Piastri",
        _ => $"Driver #{driverNumber}"
    };

    private string GetTeamName(int driverNumber) => driverNumber switch
    {
        1 or 11 => "Red Bull Racing",
        16 or 55 => "Ferrari", 
        44 or 63 => "Mercedes",
        4 or 81 => "McLaren",
        _ => "Unknown Team"
    };
}

public class SessionDto
{
    public int SessionKey { get; set; }
    public string? SessionName { get; set; }
    public DateTime DateStart { get; set; }
}

public class LapDto
{
    public int DriverNumber { get; set; }
    public double? LapDuration { get; set; }
}

public class LapTimeDto
{
    public string DriverName { get; set; } = string.Empty;
    public string Team { get; set; } = string.Empty;
    public int LapTime { get; set; } // in milliseconds
    public string Session { get; set; } = string.Empty;
}
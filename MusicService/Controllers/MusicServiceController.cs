using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MusicService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MusicServiceController : ControllerBase
    {
        static DateTime startedAt = DateTime.UtcNow;
        static int totalRequests = 0;
        static Dictionary<string, int> requestsByMethods = new Dictionary<string, int>()
        {
            [nameof(GetAllSongs)] = 0,
            [nameof(GetById)] = 0,
            [nameof(GetSongsByBandName)] = 0,
            [nameof(Info)] = 0,
            [nameof(GetStatistics)] = 0
        };
        static List<Song> songs = new List<Song>()
        {
            new Song(){Id = 0, Title = "Song1", BandName = "Band1", BandCreationYear = 2000, PublicationYear = 2010, LengthInMinutes = 2},
            new Song(){Id = 1, Title = "Song2", BandName = "Band2", BandCreationYear = 2001, PublicationYear = 2011, LengthInMinutes = 3},
            new Song(){Id = 2, Title = "Song3", BandName = "Band1", BandCreationYear = 2002, PublicationYear = 2012, LengthInMinutes = 4},
            new Song(){Id = 3, Title = "Song4", BandName = "Band4", BandCreationYear = 2003, PublicationYear = 2013, LengthInMinutes = 5},
            new Song(){Id = 4, Title = "Song5", BandName = "Band1", BandCreationYear = 2004, PublicationYear = 2014, LengthInMinutes = 6}
        };

        private static void TrackMethod(string methodName)
        {
            totalRequests++;
            requestsByMethods[methodName] += 1;
        }

        [HttpGet]
        public ActionResult<List<Song>> GetAllSongs()
        {
            TrackMethod(nameof(GetAllSongs));

            return Ok(songs);
        }

        [HttpGet("{id:int}")]
        public ActionResult<Song> GetById([FromRoute] int id)
        {
            TrackMethod(nameof(GetById));

            var song = songs.FirstOrDefault(s => s.Id == id);
            if (song != null)
            {
                return Ok(song);
            }
            else
            {
                return BadRequest("No song with such id.");
            }
        }

        [HttpGet("{bandName}")]
        public ActionResult<List<Song>> GetSongsByBandName([FromRoute] string bandName)
        {
            TrackMethod(nameof(GetSongsByBandName));

            var filteredSongs = songs.Where(s => string.Equals(s.BandName, bandName));

            return Ok(filteredSongs);
        }

        [HttpGet("info")]
        public ActionResult Info()
        {
            TrackMethod(nameof(Info));

            return Ok(new
            {
                Application = "MovieDockerExample",
                Version = "1.0.0",
                Environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production",
                Host = Environment.MachineName,
                OS = new
                {
                    Name = Environment.OSVersion.Platform.ToString(),
                    Version = Environment.OSVersion.Version.ToString()
                },
                Runtime = Environment.Version.ToString()
            });
        }

        [HttpGet("/api/statistics")]
        public ActionResult GetStatistics()
        {
            TrackMethod(nameof(GetStatistics));

            var uptime = DateTime.UtcNow - startedAt;

            return Ok(new
            {
                Host = Environment.MachineName,
                StartedAtUtc = startedAt,
                Uptime = uptime.ToString(@"dd\.hh\:mm\:ss"),
                UptimeSeconds = Math.Round(uptime.TotalSeconds, 2),
                TotalRequests = totalRequests,
                ByMethod = requestsByMethods.ToDictionary(x => x.Key, x => x.Value)
            });
        }

        [HttpPost("/api/statistics/reset")]
        public IActionResult ResetStatistics()
        {
            totalRequests = 0;

            foreach (var key in requestsByMethods.Keys)
            {
                requestsByMethods[key] = 0;
            }

            return Ok();
        }
    
    }
}

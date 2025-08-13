using System.Globalization;
using Microsoft.EntityFrameworkCore;
using MyGram.Data;
using MyGram.Models;

namespace MyGram.Services;

public class PostService : IPostService
{
    private readonly MyGramDbContext _db;
    private readonly HashSet<string> _stopWords = new()
    {
        "el","la","los","las","un","una","y","o","pero","porque","para","de","en","a","con","del","al","es","que"
    };

    public PostService(MyGramDbContext db)
    {
        _db = db;
        _db.Database.EnsureCreated();
    }

    public async Task<List<Post>> GetAllPosts()
    {
        return await _db.Posts.Include(p => p.Comments).OrderByDescending(p => p.Date).ToListAsync();
    }

    public async Task<Post> AddPost(Post post)
    {
        post.Date = DateTime.Now;
        _db.Posts.Add(post);
        await _db.SaveChangesAsync();
        return post;
    }

    public async Task<AnalysisResult> AnalyzePosts()
    {
        var posts = await _db.Posts.AsNoTracking().ToListAsync();
        var result = new AnalysisResult();

        foreach (var post in posts)
        {
            var words = post.Caption.ToLower().Split(new[] { ' ', ',', '.', '!', '?', ';', ':' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var word in words)
            {
                if (word.Length > 2 && !_stopWords.Contains(word))
                {
                    if (result.WordFrequency.ContainsKey(word)) result.WordFrequency[word]++;
                    else result.WordFrequency[word] = 1;
                }
            }
        }

        for (int i = 0; i < 24; i++)
        {
            result.PostFrequencyByHour[i] = posts.Count(p => p.Date.Hour == i);
        }

        var maxPosts = result.PostFrequencyByHour.Values.DefaultIfEmpty(0).Max();
        var bestHours = result.PostFrequencyByHour.Where(kv => kv.Value == maxPosts).Select(kv => kv.Key);
        foreach (var hour in bestHours) result.SuggestedTimes.Add($"{hour:00}:00 - {(hour + 1) % 24:00}:00");

        result.SuggestedLocation = "Bali";
        return result;
    }
}

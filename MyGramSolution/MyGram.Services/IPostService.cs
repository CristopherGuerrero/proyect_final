using MyGram.Models;

namespace MyGram.Services;

public interface IPostService
{
    Task<List<Post>> GetAllPosts();
    Task<Post> AddPost(Post post);
    Task<AnalysisResult> AnalyzePosts();
}

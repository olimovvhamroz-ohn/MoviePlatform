
using Catalog.Contracts.DTOs;
using MagicOnion;
namespace Catalog.Contracts.Contracts;

public interface IMovieService : IService<IMovieService>
{
    UnaryResult<MovieDto?> GetMovieById(long id);

    UnaryResult<List<MovieDto>> GetMoviesByIds(HashSet<long> ids);
}
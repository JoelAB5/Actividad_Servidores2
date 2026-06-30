namespace Api.Tests.Contracts;

public sealed record PaginatedListResponse<T>(
    IReadOnlyList<T> Items,
    int Pagina,
    int TamanoPagina,
    int TotalRegistros,
    int TotalPaginas);


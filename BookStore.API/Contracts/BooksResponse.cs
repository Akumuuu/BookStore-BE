namespace BookStore.API.Contracts
{
    public record BooksResponse
        (
            Guid id,
            string title,
            string description,
            decimal Price
        );

}

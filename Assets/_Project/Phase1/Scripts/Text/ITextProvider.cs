namespace Level1.Phase1
{
    /// <summary>
    /// Supplies panel text by id. Abstracts the source (CSV today, anything later)
    /// so boxes never know where their text comes from.
    /// </summary>
    public interface ITextProvider
    {
        /// <summary>Text for <paramref name="id"/>, or empty string if absent.</summary>
        string Get(string id);
    }
}

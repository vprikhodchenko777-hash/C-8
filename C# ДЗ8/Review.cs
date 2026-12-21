internal class Review : IComparable<Review>
{
    public string Author { get; }
    public int Stars { get; }
    public int Likes { get; }

    public Review(string author, int stars, int likes)
    {
        this.Author = author;
        this.Stars = stars;
        this.Likes = likes;
    }

    public int CompareTo(Review? other)
    {
        if (other is null)
        {
            return 1;
        }

        int result = other.Likes.CompareTo(this.Likes);

        if (result == 0)
        {
            result = other.Stars.CompareTo(this.Stars);
        }

        return result;
    }

    public override string ToString()
        => $"{this.Author}, оценка {this.Stars}: полезно для {this.Likes}";

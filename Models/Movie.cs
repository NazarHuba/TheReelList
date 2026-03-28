using System;

namespace TheReelList.Models
{
    public class Movie
    {
        private string _title;
        private int _releaseYear;
        private int _rating;
        
        public Guid Id { get; private set; }
        public DateTime CreatedAt { get; private set; }
        
        public string Title
        {
            get { return _title; }
            set 
            { 
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Назва не може бути порожньою");
                _title = value; 
            }
        }
        
        public int ReleaseYear
        {
            get { return _releaseYear; }
            set 
            { 
                if (value < 1888)
                    throw new ArgumentException("Рік випуску не може бути менше 1888");
                _releaseYear = value; 
            }
        }
        
        public int Rating
        {
            get { return _rating; }
            set 
            { 
                if (value < 1 || value > 10)
                    throw new ArgumentException("Рейтинг має бути від 1 до 10");
                _rating = value; 
            }
        }
        
        public Movie(string title, int releaseYear)
        {
            Id = Guid.NewGuid();
            CreatedAt = DateTime.Now;
            Title = title;
            ReleaseYear = releaseYear;
            Rating = 5;
        }
        
        public void UpdateRating(int newRating)
        {
            Rating = newRating;
        }
        
        public override string ToString()
        {
            return $"{Title} ({ReleaseYear}) - Рейтинг: {Rating}/10";
        }
    }
}
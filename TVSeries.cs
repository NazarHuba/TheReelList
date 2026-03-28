using System;

namespace TheReelList.Models
{
    public enum WatchStatus
    {
        Planned,
        InProgress,
        Watched
    }

    public class TVSeries
    {
        private string _title;
        private int _startYear;
        private int? _endYear;
        private string _genre;
        private int _totalSeasons;
        private int _rating;
        private int _currentSeason;
        private int _currentEpisode;
        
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
        
        public int StartYear
        {
            get { return _startYear; }
            set 
            { 
                if (value < 1900)
                    throw new ArgumentException("Рік початку не може бути менше 1900");
                _startYear = value; 
            }
        }
        
        public int? EndYear
        {
            get { return _endYear; }
            set { _endYear = value; }
        }
        
        public string Genre
        {
            get { return _genre; }
            set 
            { 
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Жанр не може бути порожнім");
                _genre = value; 
            }
        }
        
        public int TotalSeasons
        {
            get { return _totalSeasons; }
            set 
            { 
                if (value <= 0)
                    throw new ArgumentException("Кількість сезонів має бути більше 0");
                _totalSeasons = value; 
            }
        }
        
        public WatchStatus Status { get; set; }
        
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
        
        public int CurrentSeason
        {
            get { return _currentSeason; }
            set 
            { 
                if (value < 1 || value > TotalSeasons)
                    throw new ArgumentException($"Сезон має бути від 1 до {TotalSeasons}");
                _currentSeason = value; 
            }
        }
        
        public int CurrentEpisode
        {
            get { return _currentEpisode; }
            set 
            { 
                if (value < 1)
                    throw new ArgumentException("Номер серії має бути більше 0");
                _currentEpisode = value; 
            }
        }
        
        public TVSeries(string title, int startYear, string genre, int totalSeasons)
        {
            Id = Guid.NewGuid();
            CreatedAt = DateTime.Now;
            Title = title;
            StartYear = startYear;
            Genre = genre;
            TotalSeasons = totalSeasons;
            Status = WatchStatus.Planned;
            Rating = 5;
            CurrentSeason = 1;
            CurrentEpisode = 1;
        }
        
        public void UpdateProgress(int season, int episode)
        {
            CurrentSeason = season;
            CurrentEpisode = episode;
            Status = WatchStatus.InProgress;
        }
        
        public void NextEpisode()
        {
            CurrentEpisode++;
        }
        
        public string GetProgressString()
        {
            return $"{CurrentSeason} сезон, {CurrentEpisode} серія";
        }
        
        public string GetYearRange()
        {
            if (EndYear.HasValue)
                return $"{StartYear} - {EndYear}";
            return $"{StartYear} - дотепер";
        }
        
        public override string ToString()
        {
            string statusText = Status == WatchStatus.Planned ? "Заплановано" :
                                Status == WatchStatus.InProgress ? $"В процесі ({GetProgressString()})" :
                                "Переглянуто";
            return $"[{CreatedAt:dd.MM.yyyy}] {Title} ({GetYearRange()}) - {statusText} ⭐{Rating}/10";
        }
    }
}
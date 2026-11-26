using System.Collections.Generic;
class Program
{
    static void Main(string[] args)
    {
        Video video1 = new Video("Introduction to C#", "Code Academy", 600);
        video1.AddComment(new Comment("Daniel", "Great explanation!"));
        video1.AddComment(new Comment("Laura", "Very useful for beginners."));
        video1.AddComment(new Comment("Carlos", "I learned a lot."));
        Video video2 = new Video("Building an Arduino Robot", "Tech Lab", 850);
        video2.AddComment(new Comment("David", "Amazing robotics project."));
        video2.AddComment(new Comment("Maria", "I want to build this robot."));
        video2.AddComment(new Comment("Alex", "Excellent tutorial."));
        Video video3 = new Video("3D Printing for Beginners", "Digital Makers", 720);
        video3.AddComment(new Comment("Gabriel", "Very interesting video."));
        video3.AddComment(new Comment("Sofia", "The instructions were clear."));
        video3.AddComment(new Comment("Samuel", "Thanks for sharing!"));
        List<Video> videos = new List<Video> { video1, video2, video3 };
        foreach (Video video in videos) { video.DisplayVideoInfo(); }
    }
}

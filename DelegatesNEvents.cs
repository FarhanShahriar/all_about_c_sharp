using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace cSharpPrac
{
    public delegate int DoSomething(int a, int b);

    internal class DelegatesNEvents
    {
        public void DoIt(DoSomething doSomething,
            Func<int, int, int> func,
            Action<int, int> action)
        {
            int a = 5, b = 6;
            Console.WriteLine(doSomething(a, b));
            Console.WriteLine(func(a, b)); // third param is out param
            action(a, b); // returns nothing
        }
    }




    

    public class EventTesting 
    {
        public void DoIt()
        {
            Video video = new Video();
            video.Name = "Intersteller movie";
            VideoEncoder encoder = new VideoEncoder();

            MailService mailService = new MailService();
            TesxtService textService = new TesxtService();

            encoder.VideoEncoded += mailService.Subscriber;
            encoder.VideoEncoded += textService.Subscriber;

            encoder.VideoEncoded2 += mailService.Subscriber2;
            encoder.VideoEncoded2 += textService.Subscriber2;

            encoder.VideoEncoded3 += mailService.Subscriber3;
            encoder.VideoEncoded3 += textService.Subscriber3;

            encoder.encode(video);
        }   
    }

    class Video
    {
        public string Name { get; set; }
    }

    public delegate void VideoEncodedEventHandler(object source, EventArgs args); // .net standard
    public delegate string VideoEncodedEventHandler2(string str); // but any delegates can be used

    class VideoEncoder
    {
        //VideoEncodedEventHandler is the the event signature 
        //tells what type of methods should be executed from the subscriber
        //by checking the parameters and return type
        //kind of simler to generics: List<VideoEncodedEventHandler>
        public event VideoEncodedEventHandler VideoEncoded; 
        public event VideoEncodedEventHandler2 VideoEncoded2;
        //if we are using such delegates: public delegate void VideoEncodedEventHandler(object source, EventArgs args);
        //we do not have create any delegates ourself we can use the inbuilt: EventHandler<EventArgs>
        //VideoEventArgs is for sending arguments.
        public event EventHandler<VideoEventArgs> VideoEncoded3;

        public void encode(Video video)
        {
            Console.WriteLine("encoidng video...");
            Thread.Sleep(2000);

            OnVideoEncoded(video);
        }

        private void OnVideoEncoded(Video video)
        {
            if (VideoEncoded != null) // this checks whether there are any subscriber available
            {
                VideoEncoded(this, EventArgs.Empty); // this is the event being published
            }

            if (VideoEncoded2 != null) Console.WriteLine(VideoEncoded2($"VideoEncoded2: {video.Name}"));

            if (VideoEncoded3 != null) VideoEncoded3(this, new VideoEventArgs() { Name = video.Name });
        }
    }

    public class VideoEventArgs : EventArgs
    {
        public string Name { get; set;}
    }
 
    class MailService
    {
        public void Subscriber(Object source, EventArgs args)
        {
            Console.WriteLine("Mail sent S1...");
        }

        public string Subscriber2(string name)
        {
            Console.WriteLine("Mail sent S2...");
            return name.ToUpper();
        }

        public void Subscriber3(Object source, VideoEventArgs args)
        {
            Console.WriteLine("Mail sent S3..." + args.Name);
        }
    }

    class TesxtService
    {
        public void Subscriber(Object source, EventArgs args)
        {
            Console.WriteLine("Text sent S1...");
        }

        public string Subscriber2(string name)
        {
            Console.WriteLine("Text sent S2...");
            return name.ToUpper();
        }

        public void Subscriber3(Object source, VideoEventArgs args)
        {
            Console.WriteLine("Text sent S3..." + args.Name);
        }
    }
}

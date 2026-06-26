using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberSecurityChatbotGUI
{
    public class ActivityLogger
    {

        private List<string> activities = new List<string>();


        public void LogActivity(string action)
        {
            activities.Add(
                DateTime.Now.ToString()
                + " - "
                + action
            );
        }



        public string GetActivityLog()
        {

            if (activities.Count == 0)
            {
                return "No activity recorded yet.";
            }


            string log = "Recent Activities:\n";


            int count = 1;


            foreach (string activity in activities)
            {
                log += count + ". " + activity + "\n";
                count++;
            }


            return log;

        }

    }
}
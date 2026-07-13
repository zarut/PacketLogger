using System;
using System.IO;
using System.Collections.Generic;
using System.Text;
using System.Security;

namespace TextLog
{
    public class TextLog
    {
        private static StreamWriter streamWriter;
        private static int indent = 0;

        /// <summary>
        /// Start the logger
        /// </summary>
        public static void Start()
        {
            // check dir
            if (!Directory.Exists("Logs"))
            {
                Directory.CreateDirectory("Logs");
            }

            // open log file
            DateTime time = DateTime.Now;
            string LogfileName = time.ToString("dd.MM.yyyy-Hmmss");

            string logFile = "Logs/Log-" + LogfileName + ".log";

            streamWriter = new StreamWriter(logFile);
            LogText();
        }

        /// <summary>
        /// Add's a text log line to file
        /// </summary>
        /// <param name="showtime">Display time in log</param>
        /// <param name="line">Text to log</param>
        public static void Log(bool showtime, string line)
        {
            for (int i = indent; i > 0; i--)
            {
                streamWriter.Write("\t");
            }
            if (showtime)
            {
                DateTime tid = DateTime.Now;
                string logtid = tid.ToString("[HH:mm:ss] ");
                streamWriter.WriteLine(logtid + line);
            }
            else
            {
                streamWriter.WriteLine(line);
            }
        }

        /// <summary>
        /// Log a hex/text line to file
        /// </summary>
        /// <param name="bytes">data</param>
        /// <param name="lenght">data lenght</param>
        public static string LogHex(byte[] bytes, int lenght)
        {
            string log = "";
            int offset;
            for (offset = 0; offset < bytes.Length; )
            {
                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                System.Text.StringBuilder db = new System.Text.StringBuilder();

                int locactionint = (offset / 16) * 16;
                string location = locactionint.ToString("X4");
                sb.Append("[  DATA  ] (0x" + location + ") ");

                int loffset;
                for (loffset = 0; (loffset < 16) && (offset < bytes.Length); loffset++)
                {
                    sb.Append(" " + bytes[offset].ToString("X2"));

                    char temp = Convert.ToChar(bytes[offset]);
                    //if (System.Char.IsLetterOrDigit(temp) || CheckByte(temp))
                    if (CheckByte(temp))
                    {
                        db.Append(Convert.ToString(temp));
                    }
                    else
                    {
                        db.Append(".");
                    }
                    offset++;
                }
                for (; loffset < 16; loffset++)
                {
                    sb.Append("   ");
                    db.Append(" ");
                }
                sb.Append("   ");
                sb.Append(db);
                sb.Append("\n");

                log += sb.ToString();

                Log(false, sb.ToString());
                sb = new System.Text.StringBuilder();
                db = new System.Text.StringBuilder();
            }
            return log;
        }

        /// <summary>
        /// Used internally to check for ascii readable bytes
        /// </summary>
        /// <param name="tocheck">the char to check for ascii value</param>
        /// <returns>ascii char</returns>
        internal static bool CheckByte(char tocheck)
        {
            char[] Characters = { 
                 // numbers
                '0', '1', '2', '3', '4', '5', '6', '7', '8', '9',
                // high letters
                'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N', 'O', 'P',
                'Q', 'R', 'S', 'T', 'U', 'V', 'W', 'X', 'Y', 'Z',
                // low letters
                'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n', 'o', 'p',
                'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z',
                // ascii chars
                '$', '!', '(', ')', '&', '%', '#', '\\', '/', '=', '-', ',', '.', ' ',
                '{', '}', '[', ']', ':', ';', '>', '<', '*', '+', '^', '~', '|', '¤', 
                '"', '?', '@', '£'                                
            };

            int i;

            for (i = 0; i < Characters.Length; )
            {
                if (Characters[i].Equals(tocheck))
                {
                    return true;
                }

                i++;
            }

            return false;
        }

        /// <summary>
        /// Close logger file
        /// </summary>
        public static void Shutdown()
        {
            // Done logging, let go of the file
            streamWriter.Close();
        }

        /// <summary>
        /// Add header to file
        /// </summary>
        public static void LogText()
        {
            Log(false, " -------------------------------------------------------------");
            Log(false, " -                       Packet Logger                       -");
            Log(false, " -------------------------------------------------------------\n");
        }
    }
}

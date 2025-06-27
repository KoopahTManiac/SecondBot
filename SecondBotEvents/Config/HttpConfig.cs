using System;
using System.Collections.Generic;
using System.Text;

namespace SecondBotEvents.Config
{
    public class HttpConfig(bool fromENV, string fromFolder = "") : Config(fromENV, fromFolder)
    {
        protected override void MakeSettings()
        {
            filename = "http";
            settings.Add("Enabled");
            settings.Add("HideStatusOutput");
            settings.Add("HttpPort");
        }

        public bool GetEnabled()
        {
            return ReadSettingAsBool("Enabled", true);
        }

        public int GetHttpPort()
        {
            int port = ReadSettingAsInt("HttpPort", 8080);
            if (port > 0 && port < 65536)
            {
                return port;
            }
            return 8080;
        }
    }

}
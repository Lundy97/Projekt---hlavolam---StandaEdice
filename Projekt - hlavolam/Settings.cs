using System;
using System.Collections.Generic;
using System.Text;

namespace Projekt___hlavolam
{
    public class AppSettings
    {
        public bool EnableAnimation { get; set; } = true;
        public int AnimationDurationMs { get; set; } = 180;
        public int ShuffleMoves { get; set; } = 250;
        public int ShuffleDelayMs { get; set; } = 1;

        private static AppSettings _instance;
        public static AppSettings Instance => _instance ??= new AppSettings();
    }
}

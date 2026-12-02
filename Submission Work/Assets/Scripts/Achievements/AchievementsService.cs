using UnityEngine;

namespace Achievements.Service
{
    using Achievements.Data;
    public static class AchievementsService
    {
        
    }
}

namespace Achievements.Data
{
    public abstract class Achievement
    {
        public string Tag;
        public UIInfo Info;

        public Achievement(string tag, UIInfo info)
        {
            Tag = tag;
            Info = info;
        }
        public abstract void AddAchievement();
    }

    public class SingleConditon : Achievement
    {
        public SingleConditon(string tag, UIInfo info) : base(tag,info) {}

        public override void AddAchievement() {}
    }



    public struct UIInfo
    {
        public string Name;
    }
}
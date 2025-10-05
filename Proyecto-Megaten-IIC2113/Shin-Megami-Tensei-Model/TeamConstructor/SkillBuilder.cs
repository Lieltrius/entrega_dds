using Shin_Megami_Tensei_Model.Models;

namespace Shin_Megami_Tensei
{
    public static class SkillConstructor
    {
        private static SkillRepository? _skills;
        
        private const string DataFolder = "data";
        private const string SkillsFile = "skills.json";

        public static SkillRepository GetSkillRepository()
        {
            if (_skills != null) return _skills;

            var baseDir= AppContext.BaseDirectory;
            var skillsPath = Path.Combine(baseDir, DataFolder, SkillsFile);

            _skills = SkillRepository.LoadFromJson(skillsPath);
            return _skills;
        }
    }
}
using SchoolMS.Models;

namespace SchoolMS.Data;

public static class TeacherModuleCatalog
{
    public static Task<ModulePageViewModel?> GetAsync(DbConnectionFactory db, string key) =>
        EmsPortalData.TeacherPageAsync(db, key);
}

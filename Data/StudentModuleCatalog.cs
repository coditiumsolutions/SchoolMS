using SchoolMS.Models;

namespace SchoolMS.Data;

public static class StudentModuleCatalog
{
    public static Task<ModulePageViewModel?> GetAsync(DbConnectionFactory db, string key) =>
        EmsPortalData.StudentPageAsync(db, key);
}

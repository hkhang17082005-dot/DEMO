namespace exam_webs.EntityFrameworkCore.Seed.Host;

public class InitialHostDbBuilder
{
    private readonly exam_websDbContext _context;

    public InitialHostDbBuilder(exam_websDbContext context)
    {
        _context = context;
    }

    public void Create()
    {
        new DefaultEditionCreator(_context).Create();
        new DefaultLanguagesCreator(_context).Create();
        new HostRoleAndUserCreator(_context).Create();
        new DefaultSettingsCreator(_context).Create();

        _context.SaveChanges();
    }
}

using Hitham.Models;
using Hitham.ViewModel;

public class DashboardViewModel
{
    public List<UserGroupModel> Roles { get; set; }

    public List<UserViewModel> Users { get; set; }
    public List<WeeklyStatViewModel> WeeklyStats { get; set; }
    public List<DailyStatViewModel> DailyStats { get; set; }
    public List<CertficateModel> Certificates { get; set; }
    public List<RegionModel> Regions { get; set; }
}
public class WeeklyStatViewModel
{
    public string Week { get; set; }
    public int Students { get; set; }
    public int Teachers { get; set; }
}
public class DailyStatViewModel
{
    public string Date { get; set; }
    public int Count { get; set; }
}

using ServiceBus.Dashboard.UI.Infra;

namespace ServiceBus.Dashboard.UI.Shared.Components.IPRange;

public class ClientIpViewModel
{
    private string _activeFromPersian;
    private string _activeUntilPersian;
    private DateOnly? _activeFrom;
    private DateOnly? _activeUntil;

    public int Id { get; set; }
    public int ClientId { get; set; }
    public string IpAddress { get; set; }
    public DateOnly? ActiveFrom
    {
        get { return _activeFrom; }
        set
        {
            _activeFrom = value;

            if (value != null)
            {
                _activeFromPersian = value.Value.ToDateTime(default).ToShamsiDate();
            }
        }
    }
    public DateOnly? ActiveUntil
    {
        get { return _activeUntil; }
        set
        {
            _activeUntil = value;

            if (value != null)
            {
                _activeUntilPersian = value.Value.ToDateTime(default).ToShamsiDate();
            }
        }
    }
    public string ActiveFromPersian
    {
        get { return _activeFromPersian; }
        set
        {
            _activeFromPersian = value;
            ActiveFrom = ToDateOnly(value?.ConvertPersianDateToDateTime());
        }
    }
    public string ActiveUntilPersian
    {
        get { return _activeUntilPersian; }
        set
        {
            _activeUntilPersian = value;
            ActiveUntil = ToDateOnly(value?.ConvertPersianDateToDateTime());
        }
    }

    private DateOnly? ToDateOnly(DateTime? datetime)
    {
        if (datetime == null)
            return null;

        return DateOnly.FromDateTime(datetime.Value);
    }
}
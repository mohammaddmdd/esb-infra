using ServiceBus.Dashboard.UI._keenthemes.libs;

namespace ServiceBus.Dashboard.UI._keenthemes;

public interface IBootstrapBase
{
    void initThemeMode();
    
    void initThemeDirection();
    
    void initRtl();

    void initLayout();

    void init(IKTTheme theme);
}
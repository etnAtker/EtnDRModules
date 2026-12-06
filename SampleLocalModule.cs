using DailyRoutines.Module.Enums;
using DailyRoutines.Module.Models;
using OmenTools.Dalamud;

namespace DailyRoutines.ModulesLocal;

internal class SampleLocalModule : ModuleBase
{
    public override ModuleInfo Info { get; } = new()
    {
        Title       = "示例本地模块",
        Description = "用于演示本地模块基本结构的示例模块。",
        Category    = ModuleCategory.General,
        Author      = ["DailyRoutines"]
    };

    public override string ModuleName => nameof(SampleLocalModule);

    protected override void Init() =>
        DLog.Debug("[SampleLocalModule] 示例本地模块已初始化");

    protected override void Uninit() =>
        DLog.Debug("[SampleLocalModule] 示例本地模块已卸载");
}

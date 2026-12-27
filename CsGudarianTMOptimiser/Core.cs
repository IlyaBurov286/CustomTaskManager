using System.Xml.Linq;

namespace TMCore;

// Obj

public record ProcessInfo(
    int Pid,
    int ParentPid,
    string Name,
    string? Path = null, // string? None string Path = "None"
    DateTime? StartTime = null,
    string? DisplayName = null
);

public class ProcessNode(ProcessInfo info)
{
    public ProcessInfo Info { get; } = info;
    public List<ProcessNode> Children { get; } = [];
}

public interface IntrfProcProvider
{
    IReadOnlyList<ProcessInfo> GetAllProcesses();
    bool KillProcess(int pid);
}

public class SafeTrigger{ // ДЛЯ ИИ АГЕНТОВ
    public static readonly HashSet<string> SafeProcesses = new(StringComparer.OrdinalIgnoreCase)
    {
        "System", // НЕ УБИТЬ
        "Idle", // PID 0
        "smss.exe", // Session Manager Subsystem Загрузка
        "csrss.exe", // Консоли + треды, риск синьки
        "wininit.exe", // Инициализатор, синька
        "services.exe", // SCM синька
        "lsass.exe", // синька, security 
        "svchost.exe", // DLL manager
        "winlogon.exe", // Windows Logon Application синька
        "dwm.exe", // Dekstop Window manager анимки прочая
        "explorer.exe" // Проводник
    };
    private readonly int selfPID = Environment.ProcessId; // СВОЙ ПИД
    public bool IsSafeToKill(ProcessInfo process)
    {
        return process.Pid > 4 && // 4-ый за системой
               process.Pid != selfPID &&
               !SafeProcesses.Contains(process.Name);
    }
}

// MAIN

public class TaskEngine(IntrfProcProvider provider)
{
    private readonly SafeTrigger GuardCheck = new();

    public List<ProcessNode> BuildProcessTree() // Семья
    {
        var FirstList = provider.GetAllProcesses();
        var lookup = new Dictionary<int, ProcessNode>(FirstList.Count);
        foreach (var i in FirstList)
            lookup[i.Pid] = new ProcessNode(i); // инициилизация
        var Roots = new List<ProcessNode>();
        foreach (var node in lookup.Values)
        {
            int ppid = node.Info.ParentPid;
            if (ppid != node.Info.Pid && lookup.TryGetValue(ppid, out var ParentNode)) // защита от рекурсии
            {
                ParentNode.Children.Add(node);
                continue; // скип
            }
            Roots.Add(node);
        }
        return Roots;
    }

    public List<ProcessInfo> KillTree(ProcessNode Root, bool Dryrun = false) // Убивает всю семью
    {
        var killed = new List<ProcessInfo>();
        KillTreeRecursive(Root, Dryrun, killed);
        return killed;
    }

    private void KillTreeRecursive(ProcessNode node, bool Dryrun, List<ProcessInfo> killed)
    {
        foreach (var child in node.Children)
        {
            KillTreeRecursive(child, Dryrun, killed);
        }
        if (!GuardCheck.IsSafeToKill(node.Info))
            return;
        if (Dryrun || provider.KillProcess(node.Info.Pid))
        {
            killed.Add(node.Info);
        }
    }

    public List<ProcessInfo> PurgeByMasks(IEnumerable<string> masks, bool Dryrun = false) // По имени
    {
        var MaskList = masks.Where(m => !string.IsNullOrWhiteSpace(m)).ToList(); // зачистка от пробелов НЕТовская
        var trees = BuildProcessTree();
        var result = new List<ProcessInfo>();

        foreach (var Root in trees)
        {
            ScanAndTerminateNode(Root, MaskList, Dryrun, result);
        }

        return result;
    }
// ПРИВАТЫ
    private void ScanAndTerminateNode(ProcessNode node, List<string> masks, bool Dryrun, List<ProcessInfo> result)
    {
        bool NewMatch = masks.Any(mask => MatchesMask(node.Info, mask));
        if (NewMatch) //
        {
            result.AddRange(KillTree(node, Dryrun));
        }
        else // Проверка всей хаты
        {
            foreach (var child in node.Children)
            {
                ScanAndTerminateNode(child, masks, Dryrun, result);
            }
        }
    }

    private static bool MatchesMask(ProcessInfo info, string mask)
    {
        if (info.Name.Contains(mask, StringComparison.OrdinalIgnoreCase))
            return true;
        return info.Path is not null && info.Path.Contains(mask, StringComparison.OrdinalIgnoreCase);
    }
}
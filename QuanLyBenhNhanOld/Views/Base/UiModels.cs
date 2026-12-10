using QuanLyBenhNhan.Models;

namespace QuanLyBenhNhan.Views.Base;

public enum FieldKind { Text, Number, Date, Combo, Check, Multiline, Password, ReadOnly }

public sealed class FieldSpec
{
    public string Key { get; init; } = "";
    public string Label { get; init; } = "";
    public FieldKind Kind { get; init; } = FieldKind.Text;
    public int Width { get; init; } = 210;
    public bool FullRow { get; init; }
    public Func<IEnumerable<LookupItem>>? Items { get; init; }
    public string? DefaultText { get; init; }
}

public sealed class ColumnSpec
{
    public string Header { get; init; } = "";
    public string Property { get; init; } = "";
    public int Width { get; init; } = 120;
    public string? Format { get; init; }
    public bool RightAlign { get; init; }
    public bool Fill { get; init; }
    public bool Hidden { get; init; }
}

public enum ActionStyle { Default, Primary, Danger, Success }

public sealed class ActionSpec
{
    public string Text { get; init; } = "";
    public Action<GridEditorForm, object?> Handler { get; init; } = (_, _) => { };
    public ActionStyle Style { get; init; } = ActionStyle.Default;
    public bool RequiresSelection { get; init; } = true;
    public string? Module { get; init; }
    public string? PermissionAction { get; init; }
}

public sealed class GridEditorModel
{
    public string Title { get; init; } = "";
    public string? Subtitle { get; init; }
    public string SearchTitle { get; init; } = "Tìm kiếm";
    public string ListTitle { get; init; } = "Danh sách";
    public string DetailTitle { get; init; } = "Thông tin";
    public List<FieldSpec> SearchFields { get; init; } = new();
    public List<ColumnSpec> Columns { get; init; } = new();
    public List<FieldSpec> DetailFields { get; init; } = new();
    public List<ActionSpec> Actions { get; init; } = new();
    public Func<IReadOnlyDictionary<string, object?>, IEnumerable<object>> LoadRows { get; init; } =
        _ => Array.Empty<object>();
    public Func<object, IReadOnlyDictionary<string, object?>?> LoadDetail { get; init; } = _ => null;
    public Func<IReadOnlyDictionary<string, object?>>? NewDetail { get; init; }
    public Action<GridEditorForm, object?, IReadOnlyDictionary<string, object?>>? Save { get; init; }
    public Action<GridEditorForm, object?>? Delete { get; init; }
    public Action<GridEditorForm>? OnLoaded { get; init; }
    public bool HideDetail { get; init; }
    public int DetailHeight { get; init; } = 230;
    public int FormWidth { get; init; } = 1220;
    public int FormHeight { get; init; } = 760;
}

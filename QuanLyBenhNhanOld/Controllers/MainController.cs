using QuanLyBenhNhan.Common;
using QuanLyBenhNhan.Views;

namespace QuanLyBenhNhan.Controllers;

/// <summary>Điều phối màn hình chính và các chức năng nghiệp vụ.</summary>
public sealed class MainController
{
    public MainController(MainForm view)
    {
        view.BtnPatients.Click += (_, _) => Run(view, () => PatientController.Open(view));
        view.BtnAdmissions.Click += (_, _) => Run(view, () => AdmissionController.Open(view));
        view.BtnDischarges.Click += (_, _) => Run(view, () => DischargeController.Open(view));
        view.BtnCostSheets.Click += (_, _) => Run(view, () => BangKeController.Open(view));
        view.BtnAdvances.Click += (_, _) => Run(view, () => AdvanceController.Open(view));
        view.BtnInvoices.Click += (_, _) => Run(view, () => InvoiceController.Open(view));
        view.BtnReports.Click += (_, _) => Run(view, () => ReportController.Open(view));
        view.BtnUsers.Click += (_, _) => Run(view, () => UserController.Open(view));
        view.BtnPermissions.Click += (_, _) => Run(view, () => PermissionController.Open(view));
        view.BtnAudit.Click += (_, _) => Run(view, () => AuditController.Open(view));
        view.BtnServices.Click += (_, _) => Run(view, () => DichVuController.Open(view));
        view.BtnDepartments.Click += (_, _) => Run(view, () => KhoaController.Open(view));
        view.BtnRooms.Click += (_, _) => Run(view, () => PhongController.Open(view));
        view.BtnBeds.Click += (_, _) => Run(view, () => GiuongController.Open(view));
        view.BtnPayerTypes.Click += (_, _) => Run(view, () => PayerTypeController.Open(view));
    }

    private static void Run(IWin32Window owner, Action action)
    {
        try
        {
            action();
        }
        catch (BusinessException ex)
        {
            MessageBox.Show(owner, ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(owner, "Không mở được chức năng.\n" + ex.Message, "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

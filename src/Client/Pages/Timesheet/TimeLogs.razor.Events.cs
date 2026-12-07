using Microsoft.JSInterop;
using Shared.Enum;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Client.Pages.Timesheet
{
    public partial class TimeLogs
    {

        public async Task OnClockIn()
        {
            //this._isConfirmLoading = true;
            this._action = TimelogActionsEnum.ClockIn.ToString();
            var date = await this.timelogService.GetSystemDate();
            this._time = TimeOnly.FromDateTime(date).ToString();
            this._modalTitle = $"Log Clock in at {_time} ?";
            this._visible = true;
        }

        public async Task OnClockOut()
        {
            this._action = TimelogActionsEnum.ClockOut.ToString();
            var date = await this.timelogService.GetSystemDate();
            this._time = TimeOnly.FromDateTime(date).ToString();
            this._modalTitle = $"Log Clock out at {_time} ?";
            this._visible = true;  
        }

        public async Task OnConfirm()
        {
            if(this._action == TimelogActionsEnum.ClockIn.ToString())
                await this.SaveClockIn();

            else if (this._action == TimelogActionsEnum.ClockOut.ToString()) 
                await this.SaveClockOut();

            this._action = string.Empty;
            this._visible = false;
        }

        public async Task OnCancel()
        {
            this._modalTitle = string.Empty;
            this._action = string.Empty;
            this._visible = false;
        }
    }
}

<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/DefaultLayout.master" AutoEventWireup="true" CodeFile="Logger.aspx.cs" Inherits="Logger" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <div id="activity-error" name="activity-error">
        <asp:Label ID="LBL_ActivityLogError" runat="server"></asp:Label>
    </div>
    <div id="activity-container" style="overflow-y: scroll; height: 600px;">
        <asp:Panel ID="PNL_ActivityLog" ClientIDMode="Static" runat="server">
            <asp:Label ID="LBL_ActivityLog" runat="server"></asp:Label>
        </asp:Panel>
    </div>




    <script src="https://code.jquery.com/jquery-1.8.1.min.js"></script>
    <script language="javascript" type="text/javascript">

        $(document).ready(function () {
            $.ajaxSetup({
                cache: false
            });

            setTimeout(reloadAsync, 1000);
        });

        function reloadAsync() {

            var fullDate = new Date();


            var twoDigitMonth = (fullDate.getMonth() + 1) + ""; // Su numeracion de meses comienza en cero por lo que sumamos 1
            if (twoDigitMonth.length == 1) twoDigitMonth = "0" + twoDigitMonth;
            var twoDigitDate = fullDate.getDate() + "";
            if (twoDigitDate.length == 1) twoDigitDate = "0" + twoDigitDate;
            var currentDate = twoDigitDate + twoDigitMonth + fullDate.getFullYear();

            var activityLog = "Uploads/activity/activity_" + twoDigitDate + twoDigitMonth + fullDate.getFullYear() + ".txt";

            $("#LBL_ActivityLog").load(activityLog, function (response, status, xhr) {
                if (status == "error") {
                    var msg = "Sorry but there was an error (" + activityLog + "): ";
                    $("#activity_error").html(msg + xhr.status + " " + xhr.statusText);
                }
                else {
                    $("#error").html("");
                    setTimeout(reloadAsync, 5000);
                    $("#activity-container").scrollTop = $("#activity-container").scrollHeight;

                }

            });

        }
    </script>
</asp:Content>


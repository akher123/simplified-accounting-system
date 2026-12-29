<%@ Page Title="Voucher payment mapping" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="VoucherPaymentModes.aspx.cs" Inherits="EchoLogyxErp.Accounting.Web.VoucherPaymentModes" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

<link href="<%= ResolveUrl("~/Content/voucher-payment-modes.css") %>" rel="stylesheet" />

<div class="erp-page">
    <asp:UpdatePanel ID="upVoucherPaymentModes" runat="server" UpdateMode="Conditional">
        <ContentTemplate>

            <header class="erp-page-header">
                <p class="erp-page-kicker">Master setup</p>
                <h1 class="erp-page-title">Voucher payment mapping</h1>
                <p class="erp-page-lead">Choose which payment modes are allowed for each voucher type within a company.</p>
            </header>

            <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block" Visible="false" />

            <div class="erp-toolbar d-flex flex-wrap align-items-end gap-3">
                <div class="row g-3 align-items-end">
                    <div class="col-md-6">
                        <asp:Label runat="server" AssociatedControlID="ddlFilterCompany" CssClass="form-label">Company</asp:Label>
                        <asp:DropDownList ID="ddlFilterCompany" runat="server" CssClass="form-select"
                            AutoPostBack="true" OnSelectedIndexChanged="ddlFilterCompany_SelectedIndexChanged"
                            CausesValidation="false" />
                    </div>
                    <div class="col-md-6">
                        <asp:Label runat="server" AssociatedControlID="ddlVoucherType" CssClass="form-label">Voucher type</asp:Label>
                        <asp:DropDownList ID="ddlVoucherType" runat="server" CssClass="form-select"
                            AutoPostBack="true" OnSelectedIndexChanged="ddlVoucherType_SelectedIndexChanged"
                            CausesValidation="false" />
                    </div>
                </div>
            </div>

            <div class="card mb-3">
                <div class="card-body">
                    <p class="text-muted small mb-3">
                        Checked payment modes will be available when posting the selected voucher type for this company.
                        <asp:HyperLink ID="lnkPaymentModes" runat="server" NavigateUrl="~/PaymentModes" CssClass="ms-1">Manage payment modes</asp:HyperLink>
                    </p>

                    <asp:Panel ID="pnlNoModes" runat="server" Visible="false" CssClass="alert alert-warning mb-0">
                        No payment modes exist for this company. Add modes on the Payment modes page first.
                    </asp:Panel>

                    <asp:Panel ID="pnlMapping" runat="server" Visible="false">
                        <asp:CheckBoxList ID="chkPaymentModes" runat="server" CssClass="vpm-checkbox-list"
                            RepeatDirection="Vertical" RepeatLayout="Flow" />

                        <div class="mt-3">
                            <asp:Button ID="btnSaveMappings" runat="server" Text="Save mappings" CssClass="btn btn-primary"
                                OnClick="btnSaveMappings_Click" CausesValidation="false" />
                        </div>
                    </asp:Panel>

                    <asp:Panel ID="pnlSelectVoucher" runat="server" Visible="false" CssClass="alert alert-info mb-0">
                        Select a voucher type to configure payment modes.
                    </asp:Panel>
                </div>
            </div>

            <div class="card">
                <div class="card-header bg-white">
                    <h2 class="h6 mb-0">Current mappings (this company)</h2>
                </div>
                <div class="card-body p-0">
                    <div class="table-responsive">
                        <asp:GridView ID="gvMappings" runat="server"
                            CssClass="table table-striped table-hover align-middle table-sm mb-0"
                            GridLines="None" AutoGenerateColumns="false"
                            EmptyDataText="No mappings defined for this company yet.">
                            <Columns>
                                <asp:BoundField DataField="TypeCode" HeaderText="Voucher code" />
                                <asp:BoundField DataField="TypeName" HeaderText="Voucher type" />
                                <asp:BoundField DataField="ModeCode" HeaderText="Mode code" />
                                <asp:BoundField DataField="ModeName" HeaderText="Payment mode" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</div>

</asp:Content>
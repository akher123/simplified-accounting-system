<%@ Page Title="Chart of accounts" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ChartOfAccounts.aspx.cs" Inherits="EchoLogyxErp.Accounting.Web.ChartOfAccounts" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

<link href="<%= ResolveUrl("~/Content/chart-of-accounts.css") %>" rel="stylesheet" />

<div class="coa-page">
    <asp:UpdatePanel ID="upChartOfAccounts" runat="server" UpdateMode="Conditional">
        <ContentTemplate>

            <header class="coa-page-header">
                <p class="coa-eyebrow">Master setup</p>
                <h1 class="coa-title">Chart of accounts</h1>
                <p class="coa-lead">Unilayer account hierarchy: main groups, map classes, and GL heads.</p>
            </header>

            <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block" Visible="false" />

            <div class="coa-toolbar d-flex flex-wrap align-items-end gap-3">
                <div class="flex-grow-1">
                    <asp:Label runat="server" AssociatedControlID="ddlFilterCompany" CssClass="form-label">Company</asp:Label>
                    <asp:DropDownList ID="ddlFilterCompany" runat="server" CssClass="form-select"
                        AutoPostBack="true" OnSelectedIndexChanged="ddlFilterCompany_SelectedIndexChanged"
                        CausesValidation="false" />
                </div>
            </div>

            <asp:HiddenField ID="hfTreeJson" runat="server" Value="[]" />
            <asp:HiddenField ID="hfRecordId" runat="server" Value="0" />
            <asp:HiddenField ID="hfControlCode" runat="server" Value="" />
            <asp:HiddenField ID="hfParentCode" runat="server" Value="" />
            <asp:HiddenField ID="hfCode" runat="server" Value="" />
            <asp:HiddenField ID="hfMapCode" runat="server" Value="" />
            <asp:HiddenField ID="hfHasChildMaps" runat="server" Value="0" />
            <asp:HiddenField ID="hfHasGlHeads" runat="server" Value="0" />
            <asp:HiddenField ID="hfChildControlCode" runat="server" Value="" />

            <div class="row g-3">
                <div class="col-lg-6">
                    <div class="coa-panel">
                        <div class="coa-panel-header">Chart of accounts</div>
                        <div class="coa-panel-body">
                            <input type="search" id="coaTreeSearch" class="form-control coa-tree-search" placeholder="Search accounts" autocomplete="off" />
                            <div id="coaTreeHost"></div>
                        </div>
                    </div>
                </div>
                <div class="col-lg-6">
                    <div class="coa-panel">
                        <div class="coa-panel-header">Account entry</div>
                        <div class="coa-panel-body">
                            <div class="mb-3">
                                <asp:Label runat="server" AssociatedControlID="txtParentCode" CssClass="form-label">Parent</asp:Label>
                                <asp:TextBox ID="txtParentCode" runat="server" CssClass="form-control coa-form-readonly" ReadOnly="true" />
                            </div>
                            <div class="mb-3">
                                <asp:Label runat="server" AssociatedControlID="txtCode" CssClass="form-label">Code</asp:Label>
                                <asp:TextBox ID="txtCode" runat="server" CssClass="form-control coa-form-readonly" ReadOnly="true" />
                            </div>
                            <div class="mb-3">
                                <asp:Label runat="server" AssociatedControlID="txtAccountName" CssClass="form-label">Name</asp:Label>
                                <asp:TextBox ID="txtAccountName" runat="server" CssClass="form-control" MaxLength="150" />
                            </div>
                            <div class="coa-actions">
                                <asp:Button ID="btnAddMain" runat="server" Text="Add main group" CssClass="btn btn-success btn-sm"
                                    OnClick="btnAddMain_Click" OnClientClick="return coaTreePrepareSave('');" style="display:none" />
                                <asp:Button ID="btnAddMap" runat="server" Text="Add map class" CssClass="btn btn-success btn-sm"
                                    OnClick="btnAddMap_Click" OnClientClick="return coaTreePrepareSave('');" style="display:none" />
                                <asp:Button ID="btnAddChildMap" runat="server" Text="Add child map" CssClass="btn btn-success btn-sm"
                                    OnClick="btnAddChildMap_Click" OnClientClick="return coaTreePrepareSave('N');" style="display:none" />
                                <asp:Button ID="btnAddGl" runat="server" Text="Add GL" CssClass="btn btn-success btn-sm"
                                    OnClick="btnAddGl_Click" OnClientClick="return coaTreePrepareSave('G');" style="display:none" />
                                <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn btn-warning btn-sm"
                                    OnClick="btnUpdate_Click" CausesValidation="false" style="display:none" />
                                <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-secondary btn-sm"
                                    OnClientClick="return coaTreeClearForm();" CausesValidation="false" UseSubmitBehavior="false" />
                                <asp:Button ID="btnDeleteGl" runat="server" Text="Delete GL" CssClass="btn btn-danger btn-sm"
                                    OnClick="btnDeleteGl_Click"
                                    OnClientClick="return confirm('Delete this GL account?') &amp;&amp; coaTreePrepareSave('');"
                                    style="display:none" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</div>

<script src="<%= ResolveUrl("~/Scripts/js/chart-of-accounts-tree.js") %>"></script>

</asp:Content>
<%@ Page Title="Cost centers" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="CostCenters.aspx.cs" Inherits="EchoLogyxErp.Accounting.Web.CostCenters" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

<link href="<%= ResolveUrl("~/Content/cost-centers.css") %>" rel="stylesheet" />

<div class="cost-center-page">
    <asp:UpdatePanel ID="upCostCenters" runat="server" UpdateMode="Conditional">
        <ContentTemplate>

            <header class="cost-center-page-header">
                <p class="cost-center-eyebrow">Administration</p>
                <h1 class="cost-center-title">Cost centers</h1>
                <p class="cost-center-lead">Manage cost centers and assign them to groups within each company.</p>
            </header>

            <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block" Visible="false" />

            <div class="cost-center-toolbar d-flex flex-wrap align-items-end gap-3">
                <div class="flex-grow-1">
                    <asp:Label runat="server" AssociatedControlID="ddlFilterCompany" CssClass="form-label">Company</asp:Label>
                    <asp:DropDownList ID="ddlFilterCompany" runat="server" CssClass="form-select"
                        AutoPostBack="true" OnSelectedIndexChanged="ddlFilterCompany_SelectedIndexChanged"
                        CausesValidation="false" />
                </div>
                <asp:Button ID="btnAdd" runat="server" Text="Add cost center" CssClass="btn btn-primary"
                    OnClick="btnAdd_Click" CausesValidation="false" />
            </div>

            <div class="card cost-center-card">
                <div class="card-body">
                    <div class="table-responsive">
                        <asp:GridView ID="gvCostCenters" runat="server"
                            CssClass="table table-striped table-hover align-middle"
                            GridLines="None" AutoGenerateColumns="false" DataKeyNames="CostCenterId"
                            OnRowCommand="gvCostCenters_RowCommand" EmptyDataText="No cost centers found."
                            HeaderStyle-CssClass="table-light">
                            <Columns>
                                <asp:BoundField DataField="CostCenterCode" HeaderText="Code" />
                                <asp:BoundField DataField="CostCenterName" HeaderText="Name" />
                                <asp:BoundField DataField="GroupName" HeaderText="Group" />
                                <asp:BoundField DataField="Remarks" HeaderText="Remarks" />
                                <asp:TemplateField HeaderText="Actions" ItemStyle-CssClass="text-nowrap">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnEdit" runat="server" CssClass="btn btn-sm btn-outline-secondary me-1"
                                            CommandName="EditCostCenter" CommandArgument='<%# Eval("CostCenterId") %>' Text="Edit"
                                            CausesValidation="false" />
                                        <asp:LinkButton ID="btnDelete" runat="server" CssClass="btn btn-sm btn-outline-danger"
                                            CommandName="DeleteCostCenter" CommandArgument='<%# Eval("CostCenterId") %>' Text="Delete"
                                            CausesValidation="false"
                                            OnClientClick="return confirm('Delete this cost center?');" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>

            <div class="modal fade" id="costCenterModal" tabindex="-1" aria-labelledby="costCenterModalLabel" aria-hidden="true">
                <div class="modal-dialog modal-lg modal-dialog-scrollable">
                    <div class="modal-content">
                        <div class="modal-header cost-center-modal-header">
                            <div>
                                <h5 class="modal-title mb-0" id="costCenterModalLabel">
                                    <asp:Label ID="lblModalTitle" runat="server" Text="Add cost center" />
                                </h5>
                                <asp:Label ID="lblModalSubtitle" runat="server" CssClass="cost-center-modal-subtitle d-block"
                                    Text="Select company and group, then enter the cost center name." />
                            </div>
                            <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                        </div>
                        <div class="modal-body">
                            <asp:HiddenField ID="hfCostCenterId" runat="server" Value="0" />

                            <asp:ValidationSummary ID="valSummary" runat="server" Display="None"
                                CssClass="alert alert-danger mb-3" ValidationGroup="CostCenterModal"
                                HeaderText="Please fix the following:" />

                            <div class="cost-center-form-section">
                                <h6 class="cost-center-section-title">Assignment</h6>
                                <div class="row g-3">
                                    <div class="col-md-6">
                                        <asp:Label runat="server" AssociatedControlID="ddlModalCompany" CssClass="form-label">
                                            Company <span class="text-danger">*</span>
                                        </asp:Label>
                                        <asp:DropDownList ID="ddlModalCompany" runat="server" CssClass="form-select"
                                            AutoPostBack="true" OnSelectedIndexChanged="ddlModalCompany_SelectedIndexChanged"
                                            CausesValidation="false" />
                                        <asp:RequiredFieldValidator ID="valModalCompany" runat="server" ControlToValidate="ddlModalCompany"
                                            ValidationGroup="CostCenterModal" InitialValue=""
                                            CssClass="text-danger small field-validation-error" Display="Dynamic"
                                            ErrorMessage="Company is required." />
                                    </div>
                                    <div class="col-md-6">
                                        <asp:Label runat="server" AssociatedControlID="ddlModalCostCenterGroup" CssClass="form-label">
                                            Cost center group <span class="text-danger">*</span>
                                        </asp:Label>
                                        <asp:DropDownList ID="ddlModalCostCenterGroup" runat="server" CssClass="form-select" />
                                        <asp:RequiredFieldValidator ID="valModalGroup" runat="server" ControlToValidate="ddlModalCostCenterGroup"
                                            ValidationGroup="CostCenterModal" InitialValue=""
                                            CssClass="text-danger small field-validation-error" Display="Dynamic"
                                            ErrorMessage="Cost center group is required." />
                                    </div>
                                </div>
                            </div>

                            <div class="cost-center-form-section">
                                <h6 class="cost-center-section-title">Details</h6>
                                <div class="row g-3">
                                    <div class="col-md-4">
                                        <asp:Label runat="server" AssociatedControlID="txtCostCenterCode" CssClass="form-label">Code</asp:Label>
                                        <asp:TextBox ID="txtCostCenterCode" runat="server" CssClass="form-control" ReadOnly="true" />
                                        <asp:Label ID="lblCodeHint" runat="server" CssClass="form-text text-muted"
                                            Text="Assigned automatically (001, 002, …) when you save." />
                                    </div>
                                    <div class="col-md-8">
                                        <asp:Label runat="server" AssociatedControlID="txtCostCenterName" CssClass="form-label">
                                            Cost center name <span class="text-danger">*</span>
                                        </asp:Label>
                                        <asp:TextBox ID="txtCostCenterName" runat="server" CssClass="form-control" MaxLength="150" />
                                        <asp:RequiredFieldValidator ID="valName" runat="server" ControlToValidate="txtCostCenterName"
                                            ValidationGroup="CostCenterModal" CssClass="text-danger small field-validation-error" Display="Dynamic"
                                            ErrorMessage="Cost center name is required." />
                                    </div>
                                    <div class="col-12">
                                        <asp:Label runat="server" AssociatedControlID="txtRemarks" CssClass="form-label">Remarks</asp:Label>
                                        <asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control" MaxLength="250"
                                            TextMode="MultiLine" Rows="3" />
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="modal-footer border-top">
                            <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">Cancel</button>
                            <asp:Button ID="btnSave" runat="server" Text="Save cost center" CssClass="btn btn-primary"
                                ValidationGroup="CostCenterModal" OnClick="btnSave_Click" />
                        </div>
                    </div>
                </div>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</div>

<script src="<%= ResolveUrl("~/Scripts/js/cost-centers-modal.js") %>"></script>

</asp:Content>
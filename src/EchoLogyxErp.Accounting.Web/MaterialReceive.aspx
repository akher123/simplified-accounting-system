<%@ Page Title="Material receive" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="MaterialReceive.aspx.cs" Inherits="EchoLogyxErp.Accounting.Web.MaterialReceive" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

<link href="<%= ResolveUrl("~/Content/material-receive.css") %>" rel="stylesheet" />
<link href="<%= ResolveUrl("~/Content/voucher-posting.css") %>" rel="stylesheet" />

<div class="erp-page mr-page">
    <asp:UpdatePanel ID="upMaterialReceive" runat="server" UpdateMode="Conditional">
        <ContentTemplate>

            <header class="erp-page-header">
                <h1 class="erp-page-title">Material receive</h1>
            </header>

            <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block" Visible="false" />

            <div class="card">
                <div class="card-body">
                    <div class="row g-2 mb-3 align-items-end">
                        <div class="col-md-2">
                            <asp:Label runat="server" AssociatedControlID="txtSearchMRRNo" CssClass="form-label">MRR no</asp:Label>
                            <asp:TextBox ID="txtSearchMRRNo" runat="server" CssClass="form-control form-control-sm" />
                        </div>
                        <div class="col-md-2">
                            <asp:Label runat="server" AssociatedControlID="txtSearchReceiveNo" CssClass="form-label">Receive no</asp:Label>
                            <asp:TextBox ID="txtSearchReceiveNo" runat="server" CssClass="form-control form-control-sm" />
                        </div>
                        <div class="col-md-2">
                            <asp:Label runat="server" AssociatedControlID="txtSearchPoNo" CssClass="form-label">PO no</asp:Label>
                            <asp:TextBox ID="txtSearchPoNo" runat="server" CssClass="form-control form-control-sm" />
                        </div>
                        <div class="col-md-2">
                            <asp:Label runat="server" AssociatedControlID="txtSearchDate" CssClass="form-label">Date</asp:Label>
                            <asp:TextBox ID="txtSearchDate" runat="server" CssClass="form-control form-control-sm" TextMode="Date" />
                        </div>
                        <div class="col-md-auto">
                            <asp:Label runat="server" CssClass="form-label d-block" Text="&#160;" />
                            <div class="erp-search-actions flex-nowrap">
                                <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary btn-sm erp-btn-search"
                                    OnClick="btnSearch_Click" CausesValidation="false" />
                                <asp:Button ID="btnNewMRR" runat="server" Text="New MRR" CssClass="btn btn-primary btn-sm"
                                    OnClick="btnNewMRR_Click" CausesValidation="false" />
                            </div>
                        </div>
                    </div>
                    <div class="mr-list-grid">
                    <div class="table-responsive">
                        <asp:GridView ID="gvMaterialReceives" runat="server"
                            CssClass="table table-striped table-hover align-middle table-sm"
                            GridLines="None" AutoGenerateColumns="false" DataKeyNames="MaterialReceiveId"
                            AllowPaging="true" PageSize="20"
                            OnPageIndexChanging="gvMaterialReceives_PageIndexChanging"
                            OnRowCommand="gvMaterialReceives_RowCommand" EmptyDataText="No material receive records found."
                            HeaderStyle-CssClass="table-light">
                            <PagerSettings Mode="NumericFirstLast" PageButtonCount="5"
                                FirstPageText="First" LastPageText="Last" PreviousPageText="Previous" NextPageText="Next" />
                            <PagerStyle CssClass="mr-grid-pager" HorizontalAlign="Right" />
                            <Columns>
                                <asp:BoundField DataField="MRRNo" HeaderText="MRR" />
                                <asp:BoundField DataField="ReceiveNo" HeaderText="Receive no" />
                                <asp:BoundField DataField="PoNo" HeaderText="PO" />
                                <asp:BoundField DataField="SupplierName" HeaderText="Supplier" />
                                <asp:BoundField DataField="ReceiveDate" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd}" />
                                <asp:BoundField DataField="LineTotal" HeaderText="Amount" DataFormatString="{0:N3}"
                                    ItemStyle-CssClass="text-end" HeaderStyle-CssClass="text-end" />
                                <asp:TemplateField HeaderText="Actions" ItemStyle-CssClass="text-nowrap">
                                    <ItemTemplate>
                                        <asp:LinkButton runat="server" CommandName="EditMRR" CommandArgument='<%# Eval("MaterialReceiveId") %>'
                                            Text="Open" CssClass="btn btn-sm btn-outline-primary" CausesValidation="false" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                    </div>
                </div>
            </div>

            <div class="modal fade" id="materialReceiveEntryModal" tabindex="-1" aria-labelledby="materialReceiveEntryModalLabel" aria-hidden="true">
                <div class="modal-dialog modal-xl modal-fullscreen-lg-down modal-dialog-scrollable mr-entry-dialog">
                    <div class="modal-content">
                        <div class="modal-header vp-modal-header py-2">
                            <h5 class="modal-title mb-0" id="materialReceiveEntryModalLabel">
                                <asp:Label ID="lblModalTitle" runat="server" Text="Material receive" />
                            </h5>
                            <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                        </div>
                        <div class="modal-body py-2">
                            <asp:HiddenField ID="hfMaterialReceiveId" runat="server" Value="0" />
                            <asp:HiddenField ID="hfEditTempLineId" runat="server" Value="0" />

                            <asp:Label ID="lblModalMessage" runat="server" Visible="false" CssClass="alert alert-danger py-2 small d-block mb-2" />

                            <div class="row g-2 mr-entry-split">
                                <div class="col-lg-5">
                                    <div class="mr-master-card">
                                        <div class="mr-card-caption">Receipt details</div>
                                        <div class="mr-card-body">
                                            <div class="mb-1">
                                                <asp:Label runat="server" AssociatedControlID="txtMRRNo" CssClass="form-label">MRR no</asp:Label>
                                                <asp:TextBox ID="txtMRRNo" runat="server" CssClass="form-control mr-readonly" ReadOnly="true" />
                                            </div>
                                            <div class="mb-1">
                                                <asp:Label runat="server" AssociatedControlID="txtPoNo" CssClass="form-label">PO no</asp:Label>
                                                <asp:TextBox ID="txtPoNo" runat="server" CssClass="form-control" />
                                                <asp:RequiredFieldValidator ID="valPoNo" runat="server" ControlToValidate="txtPoNo"
                                                    ValidationGroup="MaterialReceiveEntry" CssClass="text-danger small field-validation-error" Display="Dynamic"
                                                    EnableClientScript="true" ErrorMessage="PO number is required." />
                                            </div>
                                            <div class="mb-1">
                                                <asp:Label runat="server" AssociatedControlID="ddlSupplier" CssClass="form-label">Supplier</asp:Label>
                                                <asp:DropDownList ID="ddlSupplier" runat="server" CssClass="form-select" />
                                                <asp:RequiredFieldValidator ID="valSupplier" runat="server" ControlToValidate="ddlSupplier"
                                                    InitialValue="" ValidationGroup="MaterialReceiveEntry" CssClass="text-danger small field-validation-error"
                                                    Display="Dynamic" EnableClientScript="true" ErrorMessage="Supplier is required." />
                                            </div>
                                            <div class="mb-1">
                                                <asp:Label runat="server" AssociatedControlID="txtReceiveNo" CssClass="form-label">Receive no</asp:Label>
                                                <asp:TextBox ID="txtReceiveNo" runat="server" CssClass="form-control" />
                                                <asp:RequiredFieldValidator ID="valReceiveNo" runat="server" ControlToValidate="txtReceiveNo"
                                                    ValidationGroup="MaterialReceiveEntry" CssClass="text-danger small field-validation-error" Display="Dynamic"
                                                    EnableClientScript="true" ErrorMessage="Receive number is required." />
                                            </div>
                                            <div class="mb-1">
                                                <asp:Label runat="server" AssociatedControlID="txtReceiveDate" CssClass="form-label">Receive date</asp:Label>
                                                <asp:TextBox ID="txtReceiveDate" runat="server" CssClass="form-control" TextMode="Date" />
                                                <asp:RequiredFieldValidator ID="valReceiveDate" runat="server" ControlToValidate="txtReceiveDate"
                                                    ValidationGroup="MaterialReceiveEntry" CssClass="text-danger small field-validation-error" Display="Dynamic"
                                                    EnableClientScript="true" ErrorMessage="Receive date is required." />
                                            </div>
                                            <div class="mb-1">
                                                <asp:Label runat="server" AssociatedControlID="txtBillNo" CssClass="form-label">Invoice no</asp:Label>
                                                <asp:TextBox ID="txtBillNo" runat="server" CssClass="form-control" />
                                            </div>
                                            <div class="mb-1">
                                                <asp:Label runat="server" AssociatedControlID="txtBillDate" CssClass="form-label">Invoice date</asp:Label>
                                                <asp:TextBox ID="txtBillDate" runat="server" CssClass="form-control" TextMode="Date" />
                                            </div>
                                            <div class="mb-1">
                                                <asp:Label runat="server" AssociatedControlID="ddlAccount" CssClass="form-label">Store</asp:Label>
                                                <asp:DropDownList ID="ddlAccount" runat="server" CssClass="form-select" />
                                                <asp:RequiredFieldValidator ID="valAccount" runat="server" ControlToValidate="ddlAccount"
                                                    InitialValue="" ValidationGroup="MaterialReceiveEntry" CssClass="text-danger small field-validation-error"
                                                    Display="Dynamic" EnableClientScript="true" ErrorMessage="Inventory account is required." />
                                            </div>
                                            <div>
                                                <asp:Label runat="server" AssociatedControlID="txtRemarks" CssClass="form-label">Remarks</asp:Label>
                                                <asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control" MaxLength="250" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-lg-7">
                                    <div class="mr-lines-card">
                                        <div class="mr-card-caption">Items</div>
                                        <div class="mr-card-body">
                                            <div class="row g-2 align-items-end">
                                                <div class="col-md-5">
                                                    <asp:Label runat="server" AssociatedControlID="mrItemSearch" CssClass="form-label">Item</asp:Label>
                                                    <div class="mr-item-search-wrap">
                                                        <asp:TextBox ID="mrItemSearch" runat="server" ClientIDMode="Static"
                                                            CssClass="form-control" autocomplete="off" placeholder="Search code or name" />
                                                        <asp:HiddenField ID="hfItemId" runat="server" ClientIDMode="Static" Value="0" />
                                                        <div id="mrItemSuggestions" class="mr-item-suggestions" aria-live="polite"></div>
                                                    </div>
                                                </div>
                                                <div class="col-md-2">
                                                    <asp:Label runat="server" AssociatedControlID="txtQuantity" CssClass="form-label">Qty</asp:Label>
                                                    <asp:TextBox ID="txtQuantity" runat="server" ClientIDMode="Static" CssClass="form-control" />
                                                </div>
                                                <div class="col-md-2">
                                                    <asp:Label runat="server" AssociatedControlID="txtRate" CssClass="form-label">Rate</asp:Label>
                                                    <asp:TextBox ID="txtRate" runat="server" ClientIDMode="Static" CssClass="form-control" />
                                                </div>
                                                <div class="col-md-2">
                                                    <asp:Label runat="server" AssociatedControlID="txtLineAmount" CssClass="form-label">Amount</asp:Label>
                                                    <asp:TextBox ID="txtLineAmount" runat="server" ClientIDMode="Static"
                                                        CssClass="form-control mr-readonly" ReadOnly="true" Text="0" />
                                                </div>
                                                <div class="col-md-1">
                                                    <asp:Button ID="btnAddLine" runat="server" Text="Add" CssClass="btn btn-sm btn-outline-primary w-100"
                                                        OnClick="btnAddLine_Click" CausesValidation="false" />
                                                </div>
                                            </div>
                                            <div class="mt-1">
                                                <asp:Button ID="btnCancelLineEdit" runat="server" Text="Cancel line edit" CssClass="btn btn-sm btn-link py-0"
                                                    OnClick="btnCancelLineEdit_Click" CausesValidation="false" Visible="false" />
                                            </div>

                                            <div class="table-responsive mt-2">
                                                <asp:GridView ID="gvTempLines" runat="server" CssClass="table table-sm table-striped table-hover align-middle mb-0"
                                                    GridLines="None" AutoGenerateColumns="false" DataKeyNames="MaterialReceiveTempDetailId"
                                                    OnRowCommand="gvTempLines_RowCommand" EmptyDataText="No lines yet.">
                                                    <Columns>
                                                        <asp:BoundField DataField="ItemCode" HeaderText="Code" />
                                                        <asp:BoundField DataField="ItemName" HeaderText="Item" />
                                                        <asp:BoundField DataField="Uom" HeaderText="UOM" />
                                                        <asp:BoundField DataField="Quantity" HeaderText="Qty" DataFormatString="{0:N3}" />
                                                        <asp:BoundField DataField="Rate" HeaderText="Rate" DataFormatString="{0:N3}" />
                                                        <asp:BoundField DataField="Amount" HeaderText="Amount" DataFormatString="{0:N3}" />
                                                        <asp:TemplateField HeaderText="Action">
                                                            <ItemTemplate>
                                                                <asp:LinkButton runat="server" CommandName="EditLine" CommandArgument='<%# Container.DataItemIndex %>'
                                                                    Text="Edit" CausesValidation="false" />
                                                                <asp:LinkButton runat="server" CommandName="DeleteLine" CommandArgument='<%# Container.DataItemIndex %>'
                                                                    Text="Delete" CausesValidation="false" CssClass="ms-2 text-danger" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                            <div class="mt-2 mr-footer-total small">
                                                Total: <asp:Label ID="lblLineTotal" runat="server" Text="0.000" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="modal-footer border-top flex-wrap justify-content-between py-2">
                            <asp:Button ID="btnDeleteMRR" runat="server" Text="Delete" CssClass="btn btn-sm btn-outline-danger"
                                OnClick="btnDeleteMRR_Click" CausesValidation="false"
                                OnClientClick="return confirm('Delete this material receive?');" />
                            <div class="d-flex flex-wrap gap-2">
                                <button type="button" class="btn btn-outline-secondary btn-sm" data-bs-dismiss="modal">Close</button>
                                <asp:Button ID="btnNew" runat="server" Text="Another MRR" CssClass="btn btn-outline-secondary btn-sm"
                                    OnClick="btnNew_Click" CausesValidation="false" />
                                <asp:Button ID="btnSaveMRR" runat="server" Text="Save" CssClass="btn btn-primary btn-sm"
                                    ValidationGroup="MaterialReceiveEntry" OnClick="btnSaveMRR_Click" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</div>

<script src="<%= ResolveUrl("~/Scripts/js/material-receive-modal.js") %>"></script>
<script src="<%= ResolveUrl("~/Scripts/js/material-receive-item-picker.js") %>"></script>

</asp:Content>
<%@ Page Title="Permissions" Language="C#" MasterPageFile="~/files/OfficeMaster.Master" AutoEventWireup="true" CodeBehind="permission.aspx.cs" Inherits="Website.files.permission" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!-- page content -->
        <div class="pd-20 card-box mb-30">
    <section class="ftco-section contact-section">
        <div class="container">

            <div class="row block-9 justify-content-center mb-5">
                <div class="col-md-12 mb-md-5">
                    <h2 class="text-center">Octroi des droits d'accès aux utilisateurs</h2>
                    <asp:Label ID="msg_succes" runat="server" Text="Execution Reussie pour cette Opération"></asp:Label>

                    <asp:Label ID="msg_error" runat="server" class="form-control-label" Text="Echec d'Execution pour cette Opération"></asp:Label>

                    <div class="form-group row">
                        <label  class="col-sm-12 col-md-2 col-form-label">Selectionner le Role *</label>
                          <div class="col-sm-12 col-md-10">
                        <asp:DropDownList ID="drpd_role" class="form-control" runat="server">
                            <asp:ListItem>Selectionnez le Role</asp:ListItem>
                        </asp:DropDownList></div>
                    </div>

                    <div class="form-group row">
                        <label class="control-label col-md-3 col-sm-3 col-xs-12">Recherche du Menu</label>
                         <div class="col-sm-12 col-md-10">
                        <input type="text" class="form-control" runat="server" id="txt_srch" placeholder="votre mot clé de recherche">
                        <span class="input-group-btn">
                            <button class="btn btn-info btn-fix" type="button" runat="server" id="btnsearch" onserverclick="btn_srch_Click">Recherche</button>
                        </span>
                    </div></div>

                    <div class="form-group row">
                        <label class="control-label col-md-3 col-sm-3 col-xs-12">Donnez tous les droits</label>
                         <div class="col-sm-12 col-md-10">
                        <asp:CheckBox ID="ckrole" runat="server" OnCheckedChanged="ckrole_CheckedChanged" AutoPostBack="true" />
                        <asp:Button class="btn btn-info btn-fix" ID="btnrole" Enabled="false" Style="margin-left: 10%;" runat="server" Text='Octroyer tous les droit à ce role' OnClick="btnrole_Click" OnClientClick=" return confirm('Voulez-Vous vraiment octroyer tous droits à ce role??')" />

                    </div></div>
                </div>

                <div class="col-md-12 mb-md-5">

                    <div class="table-responsive">
                        <h5 class="card-header">Liste des Menus / <a class="btn btn-space btn-primary" href="menu.aspx">Ajouter un Menu </a>/ Ajouter un role <a class="btn btn-space btn-primary" href="role.aspx">Ajouter un Role </a></h5>
                        <asp:GridView ID="gdv" runat="server" class="table table-striped"
                            ShowHeaderWhenEmpty="True" AutoGenerateColumns="False" EmptyDataText="Aucune Donnée Trouvée pour votre Rercherche" FooterStyle-Font-Bold="true"
                            EditRowStyle-Font-Bold="true" EmptyDataRowStyle-Font-Names="century" EmptyDataRowStyle-Font-Size="X-Large" EmptyDataRowStyle-HorizontalAlign="Center"
                            GridLines="None" CellSpacing="0" Width="100%" OnRowCommand="gdv_RowCommand">
                            <AlternatingRowStyle BackColor="#DCDCDC" />

                            <Columns>

                                <asp:TemplateField HeaderText="Nom du Menu" FooterText="Nom du Menu">
                                    <ItemTemplate>
                                        <asp:Label ID="lb_nm" runat="server" Text='<%# Eval("INTITULE_MENU") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Droix d'Acces" FooterText="Droix d'Acces">
                                    <ItemTemplate>
                                        <div class="form-check col-lg-3 col-md-3 col-sm-6 col-xs-12">
                                            <asp:CheckBox ID="chek" runat="server" />
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Action" FooterText="Action">
                                    <ItemTemplate>
                                        <asp:Button class="btn btn-info btn-fix" ID="btnEdit" CommandName="view" runat="server" Text='Mettre A Jour' />
                                    </ItemTemplate>

                                </asp:TemplateField>
                            </Columns>

                            <EditRowStyle Font-Bold="True"></EditRowStyle>

                            <EmptyDataRowStyle HorizontalAlign="Center" Font-Names="century" Font-Size="X-Large"></EmptyDataRowStyle>

                        </asp:GridView>

                    </div>
                    <div class="col-md-4 mb-md-5">
                    </div>
                </div>
            </div>
        </div>
    </section>
</div>
    <!-- /page content -->
</asp:Content>

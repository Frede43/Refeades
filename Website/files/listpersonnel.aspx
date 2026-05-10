<%@ Page Title="Liste des Personnels" Language="C#" MasterPageFile="~/files/OfficeMaster.Master" AutoEventWireup="true" CodeBehind="listpersonnel.aspx.cs" Inherits="Website.files.listpersonnel" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="pd-20 card-box mb-30">
        <section class="ftco-section contact-section">
            <div class="container">

                <div class="row block-9 justify-content-center mb-5">
                    <div class="col-md-12 mb-md-5">
                        <h2 class="text-center">Liste des Personnels</h2>
                        <asp:Label ID="nbr" runat="server" Text="" Font-Bold="true"></asp:Label>Personnel(s)
              
             <input type="text" class="form-control" runat="server" id="txt_srch" placeholder="votre mot clé de recherche">
                        <span class="input-group-btn">
                            <button class="btn btn-info btn-fix" type="button" runat="server" id="btnsearch" onserverclick="btn_srch_Click">Recherche</button>
                        </span>

                        <div class="table-responsive">
                            <h5 class="card-header">Liste des Personnels / <a class="btn btn-info btn-fix" href="personnel.aspx">Ajouter un Personnel</a></h5>
                            <asp:GridView ID="gdv" runat="server" class="table table-striped"
                                ShowHeaderWhenEmpty="True" AutoGenerateColumns="False" EmptyDataText="Aucune Donnée Trouvée pour votre Rercherche" FooterStyle-Font-Bold="true"
                                EditRowStyle-Font-Bold="true" EmptyDataRowStyle-Font-Names="century" EmptyDataRowStyle-Font-Size="X-Large" EmptyDataRowStyle-HorizontalAlign="Center"
                                GridLines="None" AllowPaging="True" CellSpacing="0" Width="100%" PageSize="100" OnRowCommand="gdv_RowCommand">
                                <AlternatingRowStyle BackColor="#DCDCDC" />

                                <Columns>
                                    <asp:TemplateField HeaderText="Photo">
                                        <ItemTemplate>
                                            <asp:Image ID="ihg" Width="50px" Height="50px" src='<%# string.Concat("../files/logo/",Eval("photo")) %>' runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Nom Complet">
                                        <ItemTemplate>
                                            <asp:Label ID="lb_nmpa" runat="server" Text='<%# Eval("NMPERS") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Phone">
                                        <ItemTemplate>
                                            <asp:Label ID="lb_nmpho" runat="server" Text='<%# Eval("phone") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Poste Occupé">
                                        <ItemTemplate>
                                            <asp:Label ID="lb_niv" runat="server" Text='<%# Eval("NIV_EUDE") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lb_di" runat="server" Text='<%# Eval("id") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>





                                    <asp:TemplateField HeaderText="Action">
                                        <ItemTemplate>
                                            <asp:Button class="btn btn-info btn-fix" ID="btnEdit" CommandName="view" CommandArgument='<%# Eval("id") %>' runat="server" Text='Edit' />
                                            <asp:Button ID="btn_del" class="btn btn-danger btn-fix" runat="server" CommandArgument='<%# Eval("id") %>' Text="Delete" CommandName="delete" OnClientClick=" return confirm('Voulez-Vous vraiment supprimer??')" />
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
</asp:Content>

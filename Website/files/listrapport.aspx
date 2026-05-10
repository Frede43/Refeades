<%@ Page Title="Liste des Rapports" Language="C#" MasterPageFile="~/files/OfficeMaster.Master" AutoEventWireup="true" CodeBehind="listrapport.aspx.cs" Inherits="Website.files.listrapport" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <div class="pd-20 card-box mb-30">
      <section class="ftco-section contact-section">
      <div class="container">
      
        <div class="row block-9 justify-content-center mb-5">
          <div class="col-md-12 mb-md-5">
          	<h2 class="text-center">Liste des Rapports</h2>
                <asp:Label ID="nbr" runat="server" Text="" Font-Bold="true"></asp:Label>Rapports(s)
              
             <input type="text" class="form-control" runat="server" id="txt_srch" placeholder="votre mot clé de recherche">
                    <span class="input-group-btn">
                      <button class="btn btn-info btn-fix" type="button" runat="server" id="btnsearch" onserverclick="btn_srch_Click">Recherche</button>
                    </span>

                  <div  class="table-responsive">
                          <h5 class="card-header">Liste des Rapports / <a class="btn btn-info btn-fix" href="rapport.aspx">Ajouter un Rapport</a></h5>
                       <asp:GridView ID="gdv" runat="server"  class="table table-striped table-bordered first" 
             ShowHeaderWhenEmpty="True" AutoGenerateColumns="False" EmptyDataText="Aucune Donnée Trouvée pour votre Rercherche" FooterStyle-Font-Bold="true"
             EditRowStyle-Font-Bold="true" EmptyDataRowStyle-Font-Names="century" EmptyDataRowStyle-Font-Size="X-Large" EmptyDataRowStyle-HorizontalAlign="Center"
              GridLines="Vertical" AllowPaging="True" cellspacing="0" width="100%" OnRowCommand="gdv_RowCommand"
            > 
                <AlternatingRowStyle BackColor="#DCDCDC" />
      
               <Columns>
                   <asp:TemplateField HeaderText="Domaine du Rapport" FooterText="Categorie du Rapport" Visible="false">
                        <ItemTemplate>
                            <asp:Label ID="lb_id" runat="server" Text='<%# Eval("id") %>'></asp:Label>
                        </ItemTemplate>
                       
                    </asp:TemplateField>
                        <asp:TemplateField HeaderText="Domaine du Rapport" FooterText="Categorie du Rapport">
                        <ItemTemplate>
                            <asp:Label ID="lb_cat" runat="server" Text='<%# Eval("NMCAT") %>'></asp:Label>
                        </ItemTemplate>
                       
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Titre du Rapport" FooterText="Titre du Rapport">
                        <ItemTemplate>
                            <asp:Label ID="lb_tit" runat="server" Text='<%# Eval("titre") %>'></asp:Label>
                        </ItemTemplate>
                       
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Résumé " FooterText="Résumé du Rapport">
                        <ItemTemplate>
                            <asp:Label ID="lb_res" runat="server" Text='<%# Eval("description") %>'></asp:Label>
                        </ItemTemplate>
                       
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Auteur" FooterText="Auteur du Rapport">
                        <ItemTemplate>
                            <asp:Label ID="lb_aut" runat="server" Text='<%# Eval("presentateur") %>'></asp:Label>
                        </ItemTemplate>
                       
                    </asp:TemplateField>
                   
                    <asp:TemplateField HeaderText="Date de Publication" FooterText="Date de Publication du Rapport">
                        <ItemTemplate>
                            <asp:Label ID="lb_da" runat="server" Text='<%# Eval("DatePub") %>'></asp:Label>
                        </ItemTemplate>
                       
                    </asp:TemplateField>
                 
                    <asp:TemplateField HeaderText="Status" FooterText="Status du Rapport">
                        <ItemTemplate>
                            <asp:Label ID="lb_st" runat="server" Text='<%# Eval("status") %>'></asp:Label>
                        </ItemTemplate>
                       
                    </asp:TemplateField>
                   
                     <asp:TemplateField HeaderText="Rapport" FooterText="Rapport">
                        <ItemTemplate>
                            <a runat="server" id="linkdoc" href= '<%# string.Concat("report/",Eval("Pdf"))  %>' class="text-primary" target="_blank">
                                  <asp:Label ID="lb_doc" runat="server" Text='<%# Eval("titre") %>'></asp:Label>
                               

                            </a>
                          
                        </ItemTemplate>
                     
                    </asp:TemplateField>
                     <asp:TemplateField HeaderText="Action" FooterText="Action">
                        <ItemTemplate>
                             <asp:Button class="btn btn-info btn-fix" ID="btnEdit" CommandName="view" CommandArgument='<%# Eval("id") %>'  runat="server" Text='Editer'  />
                            <asp:Button ID="btn_del" class="btn btn-danger btn-fix" runat="server" Text="Delete" CommandName="delete" CommandArgument='<%# Eval("id") %>' OnClientClick=" return confirm('Voulez-Vous vraiment supprimer??')"  />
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

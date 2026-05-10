<%@ Page Title="Liste des Partenaires" Language="C#" MasterPageFile="~/files/OfficeMaster.Master" AutoEventWireup="true" CodeBehind="listpartenaire.aspx.cs" Inherits="Website.files.listpartenaire" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="pd-20 card-box mb-30">
         <section class="ftco-section contact-section">
      <div class="container">
      
        <div class="row block-9 justify-content-center mb-5">
          <div class="col-md-12 mb-md-5">
          	<h2 class="text-center">Liste des Partenaires</h2>
                <asp:Label ID="nbr" runat="server" Text="" Font-Bold="true"></asp:Label>Partenaire(s)
              
             <input type="text" class="form-control" runat="server" id="txt_srch" placeholder="votre mot clé de recherche">
                    <span class="input-group-btn">
                      <button class="btn btn-info btn-fix" type="button" runat="server" id="btnsearch" onserverclick="btn_srch_Click">Recherche</button>
                    </span>

                  <div  class="table-responsive">
                          <h5 class="card-header">Liste des Partenaires / <a class="btn btn-info btn-fix" href="partenaires.aspx">Ajouter un Partenaire</a></h5>
                      <asp:GridView ID="gdv" runat="server" DataKeyNames="IDPART" class="table table-striped"
             ShowHeaderWhenEmpty="True" AutoGenerateColumns="False" EmptyDataText="Aucune Donnée Trouvée pour votre Rercherche" FooterStyle-Font-Bold="true"
             EditRowStyle-Font-Bold="true" EmptyDataRowStyle-Font-Names="century" EmptyDataRowStyle-Font-Size="X-Large" EmptyDataRowStyle-HorizontalAlign="Center"
              GridLines="None" AllowPaging="True" cellspacing="0" width="100%"  OnRowCommand="gdv_RowCommand" PageSize="50"
            > 
                <AlternatingRowStyle BackColor="#DCDCDC" />
      
                <Columns>
                   
                   <asp:TemplateField HeaderText="Nom du Partenaire" FooterText="Nom du Partenaire">
                        <ItemTemplate>
                            <asp:Label ID="lb_nmpa" runat="server" Text='<%# Eval("PARTEN_name") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                      <asp:TemplateField HeaderText="Email" FooterText="Email">
                        <ItemTemplate>
                            <asp:Label ID="lb_nmem" runat="server" Text='<%# Eval("email_system") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                      <asp:TemplateField HeaderText="Phone" FooterText="Phone">
                        <ItemTemplate>
                            <asp:Label ID="lb_nmpho" runat="server" Text='<%# Eval("tel") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                        <asp:TemplateField HeaderText="Pays" FooterText="Pays">
                        <ItemTemplate>
                            <asp:Label ID="lb_nmp" runat="server" Text='<%# Eval("SITE_system") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
               
                       <asp:TemplateField HeaderText="Image" FooterText="Image">
                        <ItemTemplate>
                            <asp:Image ID="Image1" runat="server" ImageUrl='<%# string.Concat("~/files/patner/",Eval("logo"))  %>'  style="height:50px;width:50px;" />
                           </ItemTemplate>
                     </asp:TemplateField>
                   
                     <asp:TemplateField HeaderText="Status" FooterText="Status">
                        <ItemTemplate>
                            <asp:Label ID="lb_nmco" runat="server" Text='<%# Eval("STATUS") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                     <asp:TemplateField HeaderText="Action" FooterText="Action">
                        <ItemTemplate>
                             <asp:Button class="btn btn-info btn-fix" ID="btnEdit" CommandName="view" CommandArgument='<%# Eval("IDPART") %>'  runat="server" Text='Edit'   />
                            <asp:Button ID="btn_del" class="btn btn-danger btn-fix" runat="server" CommandArgument='<%# Eval("IDPART") %>' Text="Delete" CommandName="delete" OnClientClick=" return confirm('Voulez-Vous vraiment supprimer??')"  />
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

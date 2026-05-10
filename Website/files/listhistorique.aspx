<%@ Page Title="Liste des Historiques" Language="C#" MasterPageFile="~/files/OfficeMaster.Master" AutoEventWireup="true" CodeBehind="listhistorique.aspx.cs" Inherits="Website.files.listhistorique" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
      <div class="pd-ltr-20 xs-pd-20-10">
        <div class="pd-20 card-box mb-30">  
        <section class="ftco-section contact-section">
      <div class="container">
      
        <div class="row block-9 justify-content-center mb-5">
          <div class="col-md-12 mb-md-5">
          	<h2 class="text-center">Historique</h2>
                <asp:Label ID="nbr" runat="server" Text="" Font-Bold="true"></asp:Label>Historique(s)
              
             <input type="text" class="form-control" runat="server" id="txt_srch" placeholder="votre mot clé de recherche">
                    <span class="input-group-btn">
                      <button class="btn btn-info btn-fix" type="button" runat="server" id="btnsearch" onserverclick="btn_srch_Click">Recherche</button>
                    </span>

                  <div  class="table-responsive">
                          <h5 class="card-header">Liste des Historiques / <a class="btn btn-info btn-fix" href="historique.aspx">Ajouter un Historique</a></h5>
                       
                        <asp:GridView ID="gdv" runat="server" class="table table-striped table-bordered first" 
             ShowHeaderWhenEmpty="True" AutoGenerateColumns="False" EmptyDataText="Aucune Donnée Trouvée pour votre Rercherche" FooterStyle-Font-Bold="true"
             EditRowStyle-Font-Bold="true" EmptyDataRowStyle-Font-Names="century" EmptyDataRowStyle-Font-Size="X-Large" EmptyDataRowStyle-HorizontalAlign="Center"
              GridLines="Vertical" AllowPaging="True" cellspacing="0" width="100%" OnRowCommand="gdv_RowCommand"
            > 
                <AlternatingRowStyle BackColor="#DCDCDC" />
      
                <Columns>
                  
                    <asp:TemplateField HeaderText="Intitulé de l'Historique">
                        <ItemTemplate>
                            <asp:Label ID="lb_nmcateg" runat="server" Text='<%# Eval("NMCAT")%>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    
                     <asp:TemplateField HeaderText="Statut" FooterText="Statut">
                        <ItemTemplate>
                            <asp:Label ID="lb_dst" runat="server" Text='<%# Eval("status") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                        <asp:TemplateField HeaderText="Historique">
                        <ItemTemplate>
                            <asp:Label ID="lb_desc" runat="server" Text='<%# Eval("Descript") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>


                     <asp:TemplateField HeaderText="Action" FooterText="Action">
                        <ItemTemplate>
                             <asp:Button class="btn btn-info btn-fix" ID="btnEdit" CommandName="view" CommandArgument='<%# Eval("id") %>'  runat="server" Text='Edit'  />
                            <asp:Button ID="btn_del" class="btn btn-danger btn-fix" runat="server" Text="Delete" CommandName="delete" CommandArgument='<%# Eval("id") %>' OnClientClick=" return confirm('Voulez-Vous vraiment supprimer??')"  />
                        </ItemTemplate>
                       
                    </asp:TemplateField>
                </Columns>

<EditRowStyle Font-Bold="True"></EditRowStyle>

<EmptyDataRowStyle HorizontalAlign="Center" Font-Names="century" Font-Size="X-Large"></EmptyDataRowStyle>
               
            </asp:GridView>

</div>
              
           
          
          </div>
             <div class="col-md-4 mb-md-5">
                 
                 </div>
        </div>
      </div>
    </section>

        </div>

        </div>
</asp:Content>

<%@ Page Title="Commentaires" Language="C#" MasterPageFile="~/files/OfficeMaster.Master" AutoEventWireup="true" CodeBehind="viewcomment.aspx.cs" Inherits="Website.files.viewcomment" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
      <div class="pd-20 card-box mb-30">
        <section class="ftco-section contact-section">
      <div class="container">
      
        <div class="row block-9 justify-content-center mb-5">
          <div class="col-md-12 mb-md-5">
          	<h2 class="text-center">Liste des Commentaires des Nouvelles/Activites/Evenement</h2>
                <asp:Label ID="nbr" runat="server" Text="" Font-Bold="true"></asp:Label>Commentaire(s)
              
             <input type="text" class="form-control" runat="server" id="txt_srch" placeholder="votre mot clé de recherche">
                    <span class="input-group-btn">
                      <button class="btn btn-info btn-fix" type="button" runat="server" id="btnsearch" onserverclick="btn_srch_Click">Recherche</button>
                    </span>

                  <div  class="table-responsive">
                          <h5 class="card-header">Liste des Nouvelles/Activites/Evenement / <a class="btn btn-info btn-fix" href="news.aspx">Ajouter un News/Evenement</a> / <a class="btn btn-info btn-fix" href="listcomment.aspx">Liste des News/Evenement</a></h5>
              

                       <asp:GridView ID="gdv" runat="server" DataKeyNames="blogcomment_id" class="table table-striped table-bordered first" 
             ShowHeaderWhenEmpty="True" AutoGenerateColumns="False" EmptyDataText="Aucune Donnée Trouvée pour votre Rercherche" ShowFooter="true" FooterStyle-Font-Bold="true"
             EditRowStyle-Font-Bold="true" EmptyDataRowStyle-Font-Names="century" EmptyDataRowStyle-Font-Size="X-Large" EmptyDataRowStyle-HorizontalAlign="Center"
              GridLines="Vertical" AllowPaging="True" cellspacing="0" width="100%" OnRowCommand="gdv_RowCommand"
            > 
                <AlternatingRowStyle BackColor="#DCDCDC" />
      
               <Columns>
                   
                        <asp:TemplateField HeaderText="Nom de l'envoyeur" >
                        <ItemTemplate>
                            <asp:Label ID="lb_cat" runat="server" Text='<%# Eval("name") %>'></asp:Label>
                        </ItemTemplate>
                       
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Commentaire">
                        <ItemTemplate>
                            <asp:Label ID="lb_tit" runat="server" Text='<%# Eval("comment") %>'></asp:Label>
                        </ItemTemplate>
                       
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Date d'envoie" >
                        <ItemTemplate>
                            <asp:Label ID="lb_res" runat="server" Text='<%# Eval("DatePub") %>'></asp:Label>
                        </ItemTemplate>
                       
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Status" >
                        <ItemTemplate>
                            <asp:Label ID="lb_stus" runat="server" Text='<%# Eval("status") %>'></asp:Label>
                        </ItemTemplate>
                       
                    </asp:TemplateField>
                   
                     <asp:TemplateField HeaderText="Action" FooterText="Action">
                        <ItemTemplate>
                             <asp:Button class="btn btn-danger btn-fix" ID="btnEdit" CommandName="view" CommandArgument='<%# Eval("id") %>'  runat="server" Text='Supprimer le commentaire'  />
                          <asp:Button class="btn btn-info btn-fix" ID="btnRetabli" CommandName="retabli" CommandArgument='<%# Eval("id") %>'  runat="server" Text='Retablir le commentaire'  />
                          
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

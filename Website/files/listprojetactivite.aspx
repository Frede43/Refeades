<%@ Page Title="Liste des Activités des Projets" Language="C#" MasterPageFile="~/files/OfficeMaster.Master" AutoEventWireup="true" CodeBehind="listprojetactivite.aspx.cs" Inherits="Website.files.listprojetactivite" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <div class="pd-20 card-box mb-30">
     <section class="ftco-section contact-section">
      <div class="container">
      
        <div class="row block-9 justify-content-center mb-5">
          <div class="col-md-12 mb-md-5">
          	<h2 class="text-center">Liste des Activités des Projets</h2>
                <asp:Label ID="nbr" runat="server" Text="" Font-Bold="true"></asp:Label>Activités des Projets(s) Bilateraux
              
             <input type="text" class="form-control" runat="server" id="txt_srch" placeholder="votre mot clé de recherche">
                    <span class="input-group-btn">
                      <button class="btn btn-info btn-fix" type="button" runat="server" id="btnsearch" onserverclick="btn_srch_Click">Recherche</button>
                    </span>

                  <div  class="table-responsive">
                          <h5 class="card-header">Liste des Activités des Projets / <a class="btn btn-info btn-fix" href="projetactivite.aspx">Ajouter une activité du projet</a></h5>
                       <asp:GridView ID="gdv" runat="server"  class="table table-striped table-bordered first" 
             ShowHeaderWhenEmpty="True" AutoGenerateColumns="False" EmptyDataText="Aucune Donnée Trouvée pour votre Rercherche" FooterStyle-Font-Bold="true"
             EditRowStyle-Font-Bold="true" EmptyDataRowStyle-Font-Names="century" EmptyDataRowStyle-Font-Size="X-Large" EmptyDataRowStyle-HorizontalAlign="Center"
              GridLines="Vertical" AllowPaging="True" cellspacing="0" width="100%" OnRowCommand="gdv_RowCommand" PageSize="1000"
            > 
                <AlternatingRowStyle BackColor="#DCDCDC" />
      
               <Columns>
                   
                        <asp:TemplateField HeaderText="Projet" >
                        <ItemTemplate>
                            <asp:Label ID="lb_cat" runat="server" Text='<%# Eval("NMCAT") %>'></asp:Label>
                        </ItemTemplate>
                       
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Intitulé de l'activité" FooterText="Titre du Programme">
                        <ItemTemplate>
                            <asp:Label ID="lb_tit" runat="server" Text='<%# Eval("titre") %>'></asp:Label>
                        </ItemTemplate>
                       
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Résumé de l'activité" FooterText="Résumé du Programme">
                        <ItemTemplate>
                            <asp:Label ID="lb_res" runat="server" Text='<%# Eval("description") %>'></asp:Label>
                        </ItemTemplate>
                       
                    </asp:TemplateField>
                  
                   
                    <asp:TemplateField HeaderText="Date de Publication de l'Activité" >
                        <ItemTemplate>
                            <asp:Label ID="lb_da" runat="server" Text='<%# Eval("DatePub") %>'></asp:Label>
                        </ItemTemplate>
                       
                    </asp:TemplateField>
                 
                    <asp:TemplateField HeaderText="Status de l'activité">
                        <ItemTemplate>
                            <asp:Label ID="lb_st" runat="server" Text='<%# Eval("status") %>'></asp:Label>
                        </ItemTemplate>
                       
                    </asp:TemplateField>
                   
                     <asp:TemplateField HeaderText="Photo" FooterText="Photo">
                        <ItemTemplate>
                            <asp:Image ID="Image1" height="150" width="250" src='<%# string.Concat("../files/proje/",Eval("video")) %>' runat="server" />
                          <%--  <video height="150" width="250" controls>

                                <source src='<%# string.Concat("../file/site/",Eval("video")) %>' type="video/mp4" />
                            </video>--%>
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

<%@ Page Title="Actualités" ValidateRequest="false" Language="C#" MasterPageFile="~/files/OfficeMaster.Master" AutoEventWireup="true" CodeBehind="news.aspx.cs" Inherits="Website.files.news" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <div class="pd-20 card-box mb-30">  
    <section class="ftco-section contact-section" runat="server" id="blog">
        <asp:Label ID="msg_succes" runat="server" Text="Execution Reussie pour cette Opération"></asp:Label>

        <asp:Label ID="msg_error" runat="server" class="form-control-label" Text="Echec d'Execution pour cette Opération"></asp:Label>

        <div class="container">

            <div class="row block-9 justify-content-center mb-5">
                <div class="col-md-12 mb-md-5">
                    <h2 class="text-center">News/Blog</h2>

                    <div class="form-group row">
                        <label  class="col-sm-12 col-md-2 col-form-label">Nom du domaine d'intervention *</label>
                           <div class="col-sm-12 col-md-10">
                        <asp:DropDownList ID="drpd_categ_bog" runat="server" data-parsley-trigger="change" autocomplete="off" class="form-control">
                            <asp:ListItem Value="-1">Selectionner le domaine d'intervention</asp:ListItem>

                        </asp:DropDownList>
                       </div>
                        <asp:LinkButton ID="linkdomaine"  runat="server" OnClick="linkdomaine_Click">Nouveau Domaine d'Intervention</asp:LinkButton>
                    
                    </div>
                     <div class="form-group row">
                        <label  class="col-sm-12 col-md-2 col-form-label">Type d'activité *</label>
                           <div class="col-sm-12 col-md-10">
                        <asp:DropDownList ID="drpd_types" runat="server" data-parsley-trigger="change" autocomplete="off" class="form-control">
                            <asp:ListItem Value="-1">Selectionner le Type d'activité</asp:ListItem>

                        </asp:DropDownList>
                       </div>
                        <asp:LinkButton ID="linktype"  runat="server" OnClick="linktype_Click">Nouveau Type d'activité</asp:LinkButton>
                    
                    </div>
                    
                      <div class="form-group row">
                        <label  class="col-sm-12 col-md-2 col-form-label">Tag de la Publication *</label>
                             <div class="col-sm-12 col-md-10">
                        <asp:DropDownList ID="drpd_tag" runat="server" data-parsley-trigger="change" autocomplete="off" class="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpd_tag_SelectedIndexChanged">
                            <asp:ListItem Value="-1">Selectionner le Tag de la Publication</asp:ListItem>

                        </asp:DropDownList></div>
                          <%-- <asp:LinkButton ID="linkajouttag" runat="server" OnClick="linkajouttag_Click"> Ajouter Plus de tag sur cette publication</asp:LinkButton> |--%>

                        <asp:LinkButton ID="linktag" ForeColor="red" runat="server" OnClick="linktag_Click">Nouveau Tag de la Publication</asp:LinkButton>
                         
                          <asp:GridView ID="gdvtag" runat="server" class="table table-striped table-bordered first" ></asp:GridView>

                            <asp:GridView ID="gdvtag1" DataKeyNames="id" Visible="false" runat="server" class="table table-striped table-bordered first" AutoGenerateColumns="false" OnRowCommand="gdvtag1_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Liste des Tags">
                                        <ItemTemplate>
                                             <asp:Label ID="lb_nmcateg" runat="server" Text='<%# Eval("NMTAG")%>'></asp:Label>
                                        </ItemTemplate>

                                    </asp:TemplateField>
                                     <asp:TemplateField HeaderText="Action" FooterText="Action">
                        <ItemTemplate>
                             <asp:Button ID="btn_del" class="btn btn-danger btn-fix" runat="server" Text="Supprimer" CommandName="del" CommandArgument='<%# Eval("id") %>' OnClientClick=" return confirm('Voulez-Vous vraiment supprimer??')"  />
                        </ItemTemplate>
                                         </asp:TemplateField>
                                </Columns>
                            </asp:GridView>

                    
                    </div>
                    <div class="form-group row">
                        <label  class="col-sm-12 col-md-2 col-form-label">Titre de la Publication *</label>
                           <div class="col-sm-12 col-md-10">
                        <input class="form-control" runat="server" id="txt_titre" type="text" placeholder="Titre de la Publication" autocomplete="off">
                    </div>
                           </div>

                    <div class="form-group row">
                        <label  class="col-sm-12 col-md-2 col-form-label">Date de Publication *</label>
                           <div class="col-sm-12 col-md-10">
                        <input id="txt_date" runat="server" type="date" data-parsley-trigger="change" placeholder="xxxxxx@gmail.com" autocomplete="off" class="form-control">
                   </div>
                               </div>
                    <div class="form-group row">
                        <label  class="col-sm-12 col-md-2 col-form-label">Status de la Publication*</label>
                       <div class="col-sm-12 col-md-10">
                        <asp:DropDownList ID="drpd_status" runat="server" data-parsley-trigger="change" autocomplete="off" class="form-control">
                            <asp:ListItem Value="publié">Publié</asp:ListItem>
                            <asp:ListItem Value="en attente">En Attente</asp:ListItem>
                            <asp:ListItem Value="prochain">A venir</asp:ListItem>
                        </asp:DropDownList>
</div>
                    </div>
                    <div class="form-group row">
                        <label  class="col-sm-12 col-md-2 col-form-label">Auteur de la Publication *</label>
                          <div class="col-sm-12 col-md-10">
                        <input id="txt_auteur" runat="server" type="text" data-parsley-trigger="change" placeholder="Auteur de la Publication" autocomplete="off" class="form-control">
                   </div>
                              </div>
                    <div class="form-group row">
                        <label  class="col-sm-12 col-md-2 col-form-label">Photo de Description *</label>
                        <div class="col-sm-12 col-md-10">
                        <asp:FileUpload ID="file_upd" data-parsley-trigger="change" placeholder="Enter user name" autocomplete="off" class="form-control" runat="server" />
</div>
                    </div>

                    <div class="form-group row">
                        <label  class="col-sm-12 col-md-2 col-form-label">Photo 2 de Description *</label>
                         <div class="col-sm-12 col-md-10">
                        <asp:FileUpload ID="file_upd2" data-parsley-trigger="change" placeholder="Enter user name" autocomplete="off" class="form-control" runat="server" />
</div>
                    </div>
                    <div class="form-group row">
                        <label  class="col-sm-12 col-md-2 col-form-label">Description de la Publication *</label>
                         <div class="col-sm-12 col-md-10">
                              <textarea id="txt_resume" runat="server" class="textarea_editor form-control border-radius-0" placeholder="Description"  data-parsley-trigger="change"></textarea>
                  
                        </div>
                    </div>
                     <div class="form-group row">
                        <label  class="col-sm-12 col-md-2 col-form-label">Bref Résumé de la Publication *</label>
                         <div class="col-sm-12 col-md-10">
                              <textarea id="txt_Resumedescript" runat="server" class="textarea_editor form-control border-radius-0" placeholder="Description"  data-parsley-trigger="change"></textarea>
                  </div>
                    </div>
                    <div class="form-group row">
                        <button class="btn btn-primary py-3 px-5" runat="server" id="btn_enreg" type="button" onserverclick="btn_enreg_ServerClick"><i class="fa fa-fw fa-lg fa-check-circle"></i>Enregistrer</button>&nbsp;&nbsp;&nbsp;<a class="btn btn-danger py-3 px-5" href="listnews.aspx"><i class="fa fa-fw fa-lg fa-times-circle"></i>Retour à la Liste</a>

                    </div>
                </div>
                <div class="col-md-4 mb-md-5">
  
                </div>
            </div>
        </div>
    </section>

    <section class="ftco-section contact-section" runat="server" id="domn" visible="false">
        <div class="container">

            <div class="row block-9 justify-content-center mb-5">
                <div class="col-md-12 mb-md-5">
                    <h2 class="text-center">Domaine d'Intervention</h2>
                    <asp:Label ID="msg_succes1" runat="server" Text="Execution Reussie pour cette Opération"></asp:Label>

                    <asp:Label ID="msg_error1" runat="server" class="form-control-label" Text="Echec d'Execution pour cette Opération"></asp:Label>

                    <div class="form-group row">
                        <label  class="col-sm-12 col-md-2 col-form-label">Nom du domaine d'intervention *</label>
                         <div class="col-sm-12 col-md-10"> 
                        <input id="txt_nm" runat="server" type="text" data-parsley-trigger="change" placeholder="Nom du domaine d'intervention" autocomplete="off" class="form-control">
                    
                         </div></div>

                    <div class="form-group row">
                        <label  class="col-sm-12 col-md-2 col-form-label">Image du domaine d'intervention </label>
                        <div class="col-sm-12 col-md-10">
                        <asp:FileUpload ID="filedom" data-parsley-trigger="change" placeholder="Enter user name" autocomplete="off" class="form-control" runat="server" />
</div>
                    </div>

                    <div class="form-group row">
                        <label  class="col-sm-12 col-md-2 col-form-label">Description du domaine d'intervention </label>
                         <div class="col-sm-12 col-md-10"> 
                              <textarea id="txt_descript" runat="server" class="textarea_editor form-control border-radius-0" placeholder="Description"  data-parsley-trigger="change"></textarea>
               
                      </div>
                    </div>
                    <div class="form-group row">
                        <button class="btn btn-primary py-3 px-5" runat="server" id="btndomain" type="button" onserverclick="btndomain_ServerClick"><i class="fa fa-fw fa-lg fa-check-circle"></i>Enregistrer</button>&nbsp;&nbsp;&nbsp;
                  <a class="btn btn-danger py-3 px-5" runat="server" id="btnretour" onserverclick="btnretour_ServerClick"><i class="fa fa-fw fa-lg fa-times-circle"></i>Retour</a>

                    </div>


                </div>
                <div class="col-md-4 mb-md-5">
                </div>
            </div>
        </div>
    </section>

     <section class="ftco-section contact-section" runat="server" id="tagform" visible="false">
      <div class="container">
     
        <div class="row block-9 justify-content-center mb-5">
          <div class="col-md-12 mb-md-5">
          	<h2 class="text-center">Tag</h2>
                   <asp:Label ID="msg_succes2" runat="server" Text="Execution Reussie pour cette Opération"></asp:Label>

                    <asp:Label ID="msg_error2" runat="server" class="form-control-label" Text="Echec d'Execution pour cette Opération"></asp:Label>

              <div class="form-group row">
                 <label  class="col-sm-12 col-md-2 col-form-label">Nom du tag *</label>
              <input type="text" id="txttag" runat="server" required="required" class="form-control">
                                      
              </div>
        
              <div class="form-group row">
                   <button class="btn btn-primary py-3 px-5" runat="server" id="bntenregtag" type="button" onserverclick="bntenregtag_ServerClick"><i class="fa fa-fw fa-lg fa-check-circle"></i>Enregistrer</button>&nbsp;&nbsp;&nbsp;
                  <a class="btn btn-danger py-3 px-5" runat="server" id="btnretourtag" onserverclick="btnretourtag_ServerClick"><i class="fa fa-fw fa-lg fa-times-circle"></i>Retour</a>

              </div>
          </div>
             <div class="col-md-4 mb-md-5">
                 
                 </div>
        </div>
      </div>
    </section>
         
     
           <section class="ftco-section contact-section" runat="server" id="typeactivite" visible="false">
      <div class="container">
     
        <div class="row block-9 justify-content-center mb-5">
          <div class="col-md-12 mb-md-5">
          	<h2 class="text-center">Type d'activité</h2>
                 <asp:Label ID="msg_succes3" runat="server" Text="Execution Reussie pour cette Opération"></asp:Label>
                           
                                <asp:Label ID="msg_error3" runat="server" class="form-control-label" Text="Echec d'Execution pour cette Opération"></asp:Label>
                         
              <div class="form-group row">
                 <label class="col-sm-12 col-md-2 col-form-label">Intitulé du Type d'activité *</label>
                    <div class="col-sm-12 col-md-10">
              <input type="text" id="txt_typeactiv" placeholder="ex : forum, formation, etc..." runat="server" required="required" class="form-control">
                                      </div>
              </div>
        
              <div class="form-group row">
                   <button class="btn btn-primary py-3 px-5" runat="server" id="bntenregactiv" type="button" onserverclick="bntenregactiv_ServerClick"><i class="fa fa-fw fa-lg fa-check-circle"></i>Enregistrer</button>&nbsp;&nbsp;&nbsp;
                  <a class="btn btn-danger py-3 px-5" runat="server" id="retour_activ" onserverclick="retour_activ_ServerClick"><i class="fa fa-fw fa-lg fa-times-circle"></i>Retour</a>

              </div>
          </div>
             <div class="col-md-4 mb-md-5">
                 
                 </div>
        </div>
      </div>
    </section>
     
     </div>
</asp:Content>

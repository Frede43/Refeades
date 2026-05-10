<%@ Page Title="Personnel" ValidateRequest="false"  Language="C#" MasterPageFile="~/files/OfficeMaster.Master" AutoEventWireup="true" CodeBehind="personnel.aspx.cs" Inherits="Website.files.personnel" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <div class="pd-20 card-box mb-30">  
    <asp:Label ID="msg_succes" runat="server" Text="Execution Reussie pour cette Opération"></asp:Label>

    <asp:Label ID="msg_error" runat="server" class="form-control-label" Text="Echec d'Execution pour cette Opération"></asp:Label>

    <section class="ftco-section contact-section" runat="server" visible="false" id="persnl">
        <div class="container">

            <div class="row block-9 justify-content-center mb-5">
                <div class="col-md-12 mb-md-5">
                    <h2 class="text-center">Personnels</h2>

                    <div class="form-group row">
                        <label  class="col-sm-12 col-md-2 col-form-label">Nom du Personnel *</label>
                            <div class="col-sm-12 col-md-10">
                        <input class="form-control" runat="server" id="txt_nm" type="text" placeholder="Nom Complet" autocomplete="off">
                    </div>
                        </div>
                    <div class="form-group row">
                        <label  class="col-sm-12 col-md-2 col-form-label">Phone du Personnel </label>
                         <div class="col-sm-12 col-md-10">
                        <input class="form-control" runat="server" id="txt_phone" type="text" placeholder="Phone du Personnel" autocomplete="off">
                  </div>
                             </div>
                    <div class="form-group row">
                        <label  class="col-sm-12 col-md-2 col-form-label">Email du Personnel *</label>
                           <div class="col-sm-12 col-md-10">
                        <input class="form-control" runat="server" id="txt_email" type="text" placeholder="Email du Personnel" autocomplete="off">
                    </div></div>
                    <div class="form-group row">
                        <label  class="col-sm-12 col-md-2 col-form-label">Poste Occupé du Personnel *</label>
                         <div class="col-sm-12 col-md-10">
                        <input class="form-control" runat="server" id="txt_service" type="text" placeholder="Poste Occupé du Personnel" autocomplete="off">
                    </div></div>
                    <div class="form-group row">
                        <label  class="col-sm-12 col-md-2 col-form-label">Adresse Complete du Personnel *</label>
                         <div class="col-sm-12 col-md-10">
                        <input class="form-control" runat="server" id="txt_adresse" type="text" placeholder="Adresse Complete du Personnel" autocomplete="off">
                    </div></div>
                    <div class="form-group row">
                        <label  class="col-sm-12 col-md-2 col-form-label">Date de Naissance du Personnel *</label>
                         <div class="col-sm-12 col-md-10">
                        <input class="form-control" runat="server" id="txt_date_naissance" type="date" placeholder="Date de Naissance du Personnel" autocomplete="off">
                    </div></div>

                    <div class="form-group row">
                        <label  class="col-sm-12 col-md-2 col-form-label">Nom d'Utilisateur (Username) *</label>
                         <div class="col-sm-12 col-md-10">
                        <input id="txtusrnm" runat="server" type="text" data-parsley-trigger="change" placeholder="Nom d'Utilisateur (Username)" autocomplete="off" class="form-control">
                        <asp:Label ID="Label1" runat="server" ForeColor="Red" Text="Si le syteme va creer automatiquement son nom d'utilisateur si vous laissez ce champs vide"></asp:Label>
                             </div>
                    </div>
                    <div class="form-group row">
                        <label  class="col-sm-12 col-md-2 col-form-label">Mot de Passe</label>
                         <div class="col-sm-12 col-md-10">
                        <input id="txtpswd" runat="server" type="password" data-parsley-trigger="change" placeholder="Mot de passe" autocomplete="off" class="form-control">
                        <asp:Label ID="Label2" runat="server" ForeColor="Red" Text="Si le syteme va creer automatiquement son mot de passe si vous laissez ce champs vide"></asp:Label>
                             </div>
                    </div>
                    <div class="form-group row">
                        <label  class="col-sm-12 col-md-2 col-form-label">Accès au Logiciel</label>
                         <div class="col-sm-12 col-md-10">
                        <asp:DropDownList ID="drpd_acces" class="form-control" runat="server">
                            <asp:ListItem Value="1">Oui</asp:ListItem>
                            <asp:ListItem Value="0">Non</asp:ListItem>
                        </asp:DropDownList>
</div>
                    </div>
                    <div class="form-group row">
                        <label  class="col-sm-12 col-md-2 col-form-label">Role d'Utilisateur</label>
                         <div class="col-sm-12 col-md-10">
                        <asp:DropDownList ID="drpd_role" class="form-control" runat="server">
                            <asp:ListItem Value="-1">Slectionner le role</asp:ListItem>
                        </asp:DropDownList>
                        <asp:LinkButton ID="linkrole" runat="server" OnClick="linkrole_Click">Nouveau Role</asp:LinkButton>
                    </div></div>
                     <div class="form-group row">
                        <label  class="col-sm-12 col-md-2 col-form-label">Rang au niveau de l'Organigramme</label>
                         <div class="col-sm-12 col-md-10">
                        <asp:DropDownList ID="drpd_rang" class="form-control" runat="server">
                            <asp:ListItem Value="1">1 rang</asp:ListItem>
                            <asp:ListItem Value="2">2 rang</asp:ListItem>
                            <asp:ListItem Value="3">3 rang</asp:ListItem>
                            <asp:ListItem Value="4">4 rang</asp:ListItem>
                            <asp:ListItem Value="5">5 rang</asp:ListItem>
                            <asp:ListItem Value="6">6 rang</asp:ListItem>
                            <asp:ListItem Value="7">7 rang</asp:ListItem>
                            <asp:ListItem Value="8">8 rang</asp:ListItem>
                            <asp:ListItem Value="9">9 rang</asp:ListItem>
                            <asp:ListItem Value="10">10 rang</asp:ListItem>
                        </asp:DropDownList>
</div>
                    </div>
                    <div class="form-group row">
                        <label  class="col-sm-12 col-md-2 col-form-label">Visibilité de l'utilisateur*</label>
                           <div class="col-sm-12 col-md-10">
                        <asp:DropDownList ID="drpd_status" runat="server" data-parsley-trigger="change" autocomplete="off" class="form-control">
                            <asp:ListItem Value="publié">Publié</asp:ListItem>
                            <asp:ListItem Value="en attente">En Attente</asp:ListItem>
                        </asp:DropDownList>
</div>
                    </div>
                    <div class="form-group row">
                        <label class="col-sm-12 col-md-2 col-form-label">Photo du Personnel</label>
                            <div class="col-sm-12 col-md-10">
                            <asp:FileUpload ID="photo" class="form-control" runat="server" />
                        </div>
                           
                    </div>
                      <div class="form-group row">
                    <label  class="col-sm-12 col-md-2 col-form-label">Profile du Personnel </label>
                           <div class="col-sm-12 col-md-10">
                <textarea id="txt_quote" runat="server" class="textarea_editor form-control border-radius-0" placeholder="Description"  data-parsley-trigger="change"></textarea>
                         </div>         
              </div>
                    <div class="form-group row">
                        <button class="btn btn-primary py-3 px-5" runat="server" id="btn_enreg" type="submit" onserverclick="btn_enreg_ServerClick"><i class="fa fa-fw fa-lg fa-check-circle"></i>Enregistrer</button>&nbsp;&nbsp;&nbsp;<a class="btn btn-danger py-3 px-5" href="listpersonnel.aspx"><i class="fa fa-fw fa-lg fa-times-circle"></i>Retour à la Liste</a>

                    </div>
                </div>
            </div>
            <div class="col-md-4 mb-md-5">
            </div>
        </div>

    </section>

    <section class="ftco-section contact-section" runat="server" visible="false" id="rlo">
        <div class="container">

            <div class="row block-9 justify-content-center mb-5">
                <div class="col-md-8 mb-md-5">
                    <h2 class="text-center">Roles d'Utilisateur du Website</h2>

                    <div class="form-group row">
                        <label  class="col-sm-12 col-md-2 col-form-label">Nom du role *</label>
                         <div class="col-sm-12 col-md-10">
                        <input type="text" id="txt_nmrole" runat="server" class="form-control col-md-7 col-xs-12">
                    </div></div>


                    <div class="form-group row">
                        <button class="btn btn-primary py-3 px-5" runat="server" id="btn_enregrole" type="button" onserverclick="btn_enregrole_ServerClick"><i class="fa fa-fw fa-lg fa-check-circle"></i>Enregistrer</button>&nbsp;&nbsp;&nbsp;<a class="btn btn-danger py-3 px-5" runat="server" id="retour" onserverclick="retour_ServerClick"><i class="fa fa-fw fa-lg fa-times-circle"></i>Retour à la Liste</a>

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

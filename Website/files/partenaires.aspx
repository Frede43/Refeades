<%@ Page Title="Partenaires" ValidateRequest="false" Language="C#" MasterPageFile="~/files/OfficeMaster.Master" AutoEventWireup="true" CodeBehind="partenaires.aspx.cs" Inherits="Website.files.partenaires" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
       <div class="pd-20 card-box mb-30">
     <section class="ftco-section contact-section">
      <div class="container">
     
        <div class="row block-9 justify-content-center mb-5">
          <div class="col-md-12 mb-md-5">
          	<h2 class="text-center">Partenaires</h2>
                <asp:Label ID="msg_succes" runat="server" Text="Execution Reussie pour cette Opération"></asp:Label>
                           
                                <asp:Label ID="msg_error" runat="server" class="form-control-label" Text="Echec d'Execution pour cette Opération"></asp:Label>
                        
              <div class="form-group row">
                 <label  class="col-sm-12 col-md-2 col-form-label">Nom du Partenaire *</label>
                     <div class="col-sm-12 col-md-10">
                  <input class="form-control" runat="server" id="txt_nm" type="text" placeholder="Nom Complet" autocomplete="off">
                              </div>
              </div>
         <div class="form-group row">
                 <label  class="col-sm-12 col-md-2 col-form-label">Phone du Partenaire </label>
                <div class="col-sm-12 col-md-10">
              <input class="form-control" runat="server" id="txt_phone" type="text" placeholder="Phone du Partenaire" autocomplete="off">
             </div>
              </div>
               <div class="form-group row">
                 <label  class="col-sm-12 col-md-2 col-form-label">Email du Partenaire </label>
                      <div class="col-sm-12 col-md-10">
              <input class="form-control" runat="server" id="txt_email" type="text" placeholder="Phone du Partenaire" autocomplete="off">
             </div>
              </div>
                 <div class="form-group row">
                 <label  class="col-sm-12 col-md-2 col-form-label">Website du Partenaire </label>
                        <div class="col-sm-12 col-md-10">
              <input class="form-control" runat="server" id="txt_WebSite" type="text" placeholder="Phone du Partenaire" autocomplete="off">
             </div>
              </div>
               <div class="form-group row">
                    <label  class="col-sm-12 col-md-2 col-form-label">Status du Partenaire</label>
                      <div class="col-sm-12 col-md-10">
                                   <asp:DropDownList ID="drpd_status" runat="server" data-parsley-trigger="change" autocomplete="off" class="form-control">
                                              <asp:ListItem Value="publié">Publié</asp:ListItem>
                                              <asp:ListItem Value="en attente">En Attente</asp:ListItem>
                                         </asp:DropDownList>
                         </div>
              </div>
               <div class="form-group row">
                  <label  class="col-sm-12 col-md-2 col-form-label">Logo </label>
                      <div class="col-sm-12 col-md-10">
                                    <asp:FileUpload ID="photo" data-parsley-trigger="change"  placeholder="Enter user name" autocomplete="off" class="form-control" runat="server" />
           </div>
               </div>
              
              <div class="form-group row">
                   <button class="btn btn-primary py-3 px-5" runat="server" id="btn_enreg" type="button" onserverclick="btn_enreg_ServerClick"><i class="fa fa-fw fa-lg fa-check-circle"></i>Enregistrer</button>&nbsp;&nbsp;&nbsp;<a class="btn btn-danger py-3 px-5" href="listpartenaire.aspx"><i class="fa fa-fw fa-lg fa-times-circle"></i>Retour à la Liste</a>

              </div>
          </div>
             <div class="col-md-4 mb-md-5">
                 
                 </div>
        </div>
      </div>
    </section>
           </div>
</asp:Content>

<%@ Page Title="Profile" ValidateRequest="false" Language="C#" MasterPageFile="~/files/OfficeMaster.Master" AutoEventWireup="true" CodeBehind="profile.aspx.cs" Inherits="Website.files.profile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    
                             
    <div class="pd-20 card-box mb-30">    
      <section class="ftco-section contact-section" runat="server">
             <asp:Label ID="msg_succes" runat="server" Text="Execution Reussie pour cette Opération"></asp:Label>
                           
                                <asp:Label ID="msg_error" runat="server" class="form-control-label" Text="Echec d'Execution pour cette Opération"></asp:Label>
                     	
      <div class="container">
      <div class="col-md-4 mb-md-5">
                 <asp:Image ID="imgus" runat="server" style="border-radius: 50%;display: block;width:50%; margin-left: 130%;
  margin-right: auto;" />
                 </div>
        <div class="row block-9 justify-content-center mb-5">
          <div class="col-md-12 mb-md-5">
          	<h2 class="text-center" runat="server" id="lbnm"></h2>
           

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
               <input id="txt_email" runat="server" type="email" data-parsley-trigger="change" placeholder="xxxxxx@gmail.com" autocomplete="off" class="form-control">
                      </div>                               
              </div>
                 <div class="form-group row">
                 <label  class="col-sm-12 col-md-2 col-form-label">Poste Occupé du Personnel *</label>
                      <div class="col-sm-12 col-md-10">
              <input class="form-control" runat="server" id="txt_service" type="text" placeholder="Poste Occupé du Personnel" autocomplete="off">
             </div>
              </div>
                    <div class="form-group row">
                 <label  class="col-sm-12 col-md-2 col-form-label">Adresse Complete du Personnel *</label>
                         <div class="col-sm-12 col-md-10">
              <input class="form-control" runat="server" id="txt_adresse" type="text" placeholder="Adresse Complete du Personnel" autocomplete="off">
             </div>
              </div>
                 <div class="form-group row">
                 <label  class="col-sm-12 col-md-2 col-form-label">Date de Naissance du Personnel *</label>
              <div class="col-sm-12 col-md-10">
                     <input class="form-control" runat="server" id="txt_date_naissance" type="date" placeholder="Date de Naissance du Personnel" autocomplete="off">
             </div>
              </div>
              
        <div class="form-group row">
                                <label  class="col-sm-12 col-md-2 col-form-label">Nom d'Utilisateur (Username) *</label>
             <div class="col-sm-12 col-md-10">                     
            <input id="txtusrnm" runat="server"  type="text" data-parsley-trigger="change" placeholder="Nom d'Utilisateur (Username)" autocomplete="off" class="form-control">
                                    <asp:Label ID="Label1" runat="server" ForeColor="Red" Text="Si le syteme va creer automatiquement son nom d'utilisateur si vous laissez ce champs vide"></asp:Label>
                                </div>
                            </div>
                        <div class="form-group row">
                                <label  class="col-sm-12 col-md-2 col-form-label">Mot de Passe</label>
                             <div class="col-sm-12 col-md-10">     
                            <input id="txtpswd" runat="server" type="password" data-parsley-trigger="change" placeholder="Mot de passe" autocomplete="off" class="form-control">
                                  <asp:Label ID="Label2" runat="server"  ForeColor="Red" Text="Si le syteme va creer automatiquement son mot de passe si vous laissez ce champs vide"></asp:Label>
                                </div>  
                            </div>
         
                      <div class="form-group row">
                                <label  class="col-sm-12 col-md-2 col-form-label">Photo du Personnel</label>
                           <div class="col-sm-12 col-md-10">
                                <div class="col-md-9 col-sm-9 col-xs-12">
                                    <asp:FileUpload ID="photo" class="form-control" runat="server" />
                                </div>
                               </div>
                            </div>

              <div class="form-group row">
                    <button class="btn btn-primary py-3 px-5" runat="server" id="btn_enreg" type="button" onserverclick="btn_enreg_ServerClick"><i class="fa fa-fw fa-lg fa-check-circle"></i>Enregistrer</button>
              </div>
              </div>
          </div>
            
        </div>
   
    </section>
							 </div>
</asp:Content>

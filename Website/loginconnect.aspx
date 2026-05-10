<%@ Page Title="" Language="C#" MasterPageFile="~/PageMaster.Master" AutoEventWireup="true" CodeBehind="loginconnect.aspx.cs" Inherits="Website.loginconnect" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    
    <section class="ftco-section contact-section">
      <div class="container">
         <asp:Label ID="msg_succes" runat="server" Text="Execution Reussie pour cette Opération"></asp:Label>
      <asp:label ID="msg_error" ForeColor="Red" runat="server" class="form-control-label" Text="Echec d'Execution pour cette Opération"></asp:label>
                
        <div class="row block-9 justify-content-center mb-5">
          <div class="col-md-8 mb-md-5">
          	<h2 class="text-center">Connexion</h2>
              <div class="form-group">
                <input type="text" runat="server" id="txt_usernm" class="form-control" placeholder="Nom d'utilisateur" >
              </div><br />
              <div class="form-group">
                <input type="password" runat="server" id="txt_pswd" class="form-control" placeholder="Mot de passe">
              </div>
            <br />
              <div class="form-group">
                     <a class="btn btn-primary py-3 px-5" id="btn_connect" runat="server" onserverclick="btn_connect_ServerClick"><i class="fa fa-sign-in fa-lg fa-fw"></i>Se Connecter</a>
                
              </div>
            
          </div>
        </div>

      </div>
    </section>

</asp:Content>

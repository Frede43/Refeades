<%@ Page Title="Oups" Language="C#" MasterPageFile="~/files/OfficeMaster.Master" AutoEventWireup="true" CodeBehind="oups.aspx.cs" Inherits="Website.files.oups" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <div class="pd-20 card-box mb-30">
         <section class="ftco-section contact-section">
      <div class="container">
     
        <div class="row block-9 justify-content-center mb-5">
          <div class="col-md-8 mb-md-5">
          	<h2 class="text-center" style="color:red;">Message d'alert</h2>
              <br />
              <div class="form-group">
                   <img src="logo/ouf.jpg" class="img-circle img-responsive" style="width:30%;margin-left:35%" />
              <h1 class="error-number">Alert</h1>
              <h2>Vous n'avez pas accès à la page que vous voulez acceder. Il faut demander l'accès à l'Administrateur</h2>
             
              </div>
              
          </div>
             <div class="col-md-4 mb-md-5">
                 
                 </div>
        </div>
      </div>
    </section>
         </div>
</asp:Content>

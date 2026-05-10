<%@ Page Title="" ValidateRequest="false" Language="C#" MasterPageFile="~/PageMaster.Master" AutoEventWireup="true" CodeBehind="equipe.aspx.cs" Inherits="Website.equipe" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!-- Header Start -->
    <div class="container-fluid bg-breadcrumb" style="background-image: url('images/1.gif');" runat="server" id="sectblog">
        <div class="container text-center py-5" style="max-width: 900px;">
            <h4 class="text-white display-4 mb-4 wow fadeInDown" data-wow-delay="0.1s" runat="server" id="nouvel">Our Team</h4>
            <ol class="breadcrumb d-flex justify-content-center mb-0 wow fadeInDown" data-wow-delay="0.3s">
                <li class="breadcrumb-item"><a href="home.aspx">Home</a></li>
                <li class="breadcrumb-item"><a href="#">Team</a></li>
            </ol>
        </div>
    </div>
    <!-- Header End -->

    <!-- Team Start -->
    <div class="container-fluid team pt-6 pb-6">
        <div class="container">
            <div class="text-center mx-auto wow fadeInUp" data-wow-delay="0.1s" style="max-width: 600px;">
                <h4 class="text-white text-uppercase">Our Team</h4>
                <h1 class="display-5 text-white mb-4">Expert professionals committed to you</h1>
            </div>
            <div class="row g-4">
                 <asp:ListView ID="listperso" runat="server">
     <ItemTemplate>
                <div class="col-lg-3 col-md-6 wow fadeInUp" data-wow-delay="0.4s">
    <div class="team-item">
        <div class="position-relative overflow-hidden">
            <img class="img-fluid w-100" src='<%# string.Concat("../files/logo/", Eval("PHOTO")) %>' alt='Photo de <%# Eval("NMPERS") %>'>
            <div class="team-social">
                <img class="img-fluid w-100" src='<%# string.Concat("../files/logo/", Eval("PHOTO")) %>' alt="">
            </div>
        </div>
        <div class="text-center p-4">
            <h5 class="mb-1"><%# Eval("NMPERS") %></h5>
            <span><%# Eval("NIV_EUDE") %></span>
        </div>
    </div>
</div>
             </ItemTemplate>

    <EmptyDataTemplate>
        <div class="text-center py-5">
            <h5 class="text-light">No team is available at the moment.</h5>
        </div>
    </EmptyDataTemplate>
</asp:ListView>
                
              
            </div>
        </div>
    </div>
    <!-- Team End -->

</asp:Content>

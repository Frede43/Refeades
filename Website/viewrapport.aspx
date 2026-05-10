<%@ Page Title="" Language="C#" MasterPageFile="~/PageMaster.Master" AutoEventWireup="true" CodeBehind="viewrapport.aspx.cs" Inherits="Website.viewrapport" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <!-- Page Header Start -->
        <div class="container-fluid page-header py-5" runat="server" id="sectblogdetail" style="background-image: url('images/bg_1.jpg');">
            <div class="container text-center py-5">
                <h1 class="display-2 text-white mb-4 animated slideInDown" runat="server" id="rappor">Services</h1>
                <nav aria-label="breadcrumb animated slideInDown">
                    <ol class="breadcrumb justify-content-center mb-0">
                        <li class="breadcrumb-item"><a href="#" runat="server" id="accuei">Home</a></li>
                        <li class="breadcrumb-item"><a href="#" runat="server" id="txttitle">Pages</a></li>
                        <li class="breadcrumb-item"><a href="#" runat="server" id="txttitle1">Pages</a></li>
                    </ol>
                </nav>
            </div>
        </div>
        <!-- Page Header End -->
      <!-- Fact Start -->
    <div class="container-fluid bg-secondary py-5">
        <div class="container">
            <div class="row">
                <div class="col-lg-3 wow fadeIn" data-wow-delay=".1s">
                    <div class="d-flex counter">
                        <h1 class="me-3 text-primary counter-value" runat="server" id="txtanneexist">99</h1>
                        <h5 class="text-white mt-1" runat="server" id="annexp">Success in getting happy customer</h5>
                    </div>
                </div>
                <div class="col-lg-3 wow fadeIn" data-wow-delay=".3s">
                    <div class="d-flex counter">
                        <h1 class="me-3 text-primary counter-value" runat="server" id="txtmembr">25</h1>

                        <h5 class="text-white mt-1" runat="server" id="membe">Thousands of successful business</h5>
                    </div>
                </div>
                <div class="col-lg-3 wow fadeIn" data-wow-delay=".5s">
                    <div class="d-flex counter">
                        <h1 class="me-3 text-primary counter-value" runat="server" id="txtpersimpact">120</h1>

                        <h5 class="text-white mt-1" runat="server" id="persimpact">Total clients who love HighTech</h5>
                    </div>
                </div>
                <div class="col-lg-3 wow fadeIn" data-wow-delay=".7s">
                    <div class="d-flex counter">
                        <h1 class="me-3 text-primary counter-value" runat="server" id="txtparternkit">5</h1>
                        <h5 class="text-white mt-1" runat="server" id="parternkit">Partners</h5>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <!-- Fact End -->
      <!-- Blog Start -->
    <div class="container-fluid py-5 wow fadeInUp" data-wow-delay="0.1s">
        <div class="container py-5">
            <div class="row g-5">
                <div class="col-lg-8">
                    <!-- Blog Detail Start -->
                    <div class="mb-5">
                         <h1 class="mb-4" runat="server" id="txttitle2">Diam dolor est labore duo ipsum clita sed et lorem tempor duo</h1>
                       <p runat="server" visible="false" id="txtresume">Quisquam esse aliquam fuga distinctio, quidem delectus veritatis reiciendis. Nihil explicabo quod, est eos ipsum. Unde aut non tenetur tempore, nisi culpa voluptate maiores officiis quis vel ab consectetur suscipit veritatis nulla quos quia aspernatur perferendis, libero sint. Error, velit, porro. Deserunt minus, quibusdam iste enim veniam, modi rem maiores.</p>
           
                         <embed runat="server" id="imgreport" toolbar style="width:100%;height:700px;" src='<%# string.Concat("../files/report/",Eval("Pdf")) %>'  />

                        
                    </div>
                    <!-- Blog Detail End -->

                </div>

                <!-- Sidebar Start -->
                <div class="col-lg-4">
                    <!-- Search Form Start -->
                    <div class="mb-5 wow slideInUp" data-wow-delay="0.1s">
                        <div class="input-group">
                            <input type="text" class="form-control p-3" runat="server" id="txt_srch" placeholder="Faites votre recherche ici">
                            <button class="btn btn-primary px-4" runat="server" id="btnsearch" onserverclick="btn_srch_Click"><i class="bi bi-search"></i></button>
                        </div>
                    </div>
                    <!-- Search Form End -->


                    <!-- Recent Post Start -->
                    <div class="mb-5 wow slideInUp" data-wow-delay="0.1s">
                        <div class="section-title section-title-sm position-relative pb-3 mb-4">
                             <h3>Rapports Populaires</h3>
                        </div>
                         <asp:ListView ID="listv" runat="server" DataKeyNames="IDEDU" OnItemCommand="listv_ItemCommand">
                    	<EmptyDataTemplate>
   <h2 class="mb-4" style="color:red; text-align:center;">Aucun Témoignage</h2>
</EmptyDataTemplate>
                    <ItemTemplate>
                                <div class="d-flex rounded overflow-hidden mb-3">
                                    <img class="img-fluid" src='<%# string.Concat("../files/report/",Eval("video")) %>' style="width: 100px; height: 100px; object-fit: cover;" alt="">
                                      <asp:LinkButton class="h5 fw-semi-bold d-flex align-items-center bg-light px-3 mb-0" runat="server" CommandName="viewrap" CommandArgument='<%# Eval("id") %>'><span><%# Eval("titre") %></span></asp:LinkButton>

                            </a>
                                </div>
                            </ItemTemplate>
                        </asp:ListView>

                    </div>
                    <!-- Recent Post End -->


                </div>
                <!-- Sidebar End -->
            </div>
        </div>
    </div>
    <!-- Blog End -->
</asp:Content>

<%@ Page Title="" Language="C#" MasterPageFile="~/PageMaster.Master" AutoEventWireup="true" CodeBehind="faqs.aspx.cs" Inherits="Website.faqs" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <!-- Header Start -->
        <div class="container-fluid bg-breadcrumb" runat="server" id="sectabout" style="background-image: url('images/1.gif');">
            <div class="container text-center py-5" style="max-width: 900px;" >
                <h4 class="text-white display-4 mb-4 wow fadeInDown" data-wow-delay="0.1s">Learn More</h4>
                <ol class="breadcrumb d-flex justify-content-center mb-0 wow fadeInDown" data-wow-delay="0.3s">
                    <li class="breadcrumb-item"><a href="home.aspx">Information</a></li>
                    <li class="breadcrumb-item"><a href="#">FAQs</a></li>
                </ol>    
            </div>
        </div>
        <!-- Header End -->
     
<!-- FAQs Start -->
   
<!-- FAQ START -->
<div class="container-fluid faq-section bg-light py-5">
    <div class="container py-5">
        <div class="row g-5 align-items-center">
            <div class="col-xl-6 wow fadeInLeft" data-wow-delay="0.2s">
                <div class="h-100">
                    <div class="mb-5">
                        <h4 class="fw-bold" style="color:#50B280;">Important Information (Question:Q/Answer:R)</h4>
                        <h1 class="display-8 mb-0" runat="server" id="txttitre"></h1>
                    </div>
                    <div class="accordion" id="accordionExample">
                        <asp:ListView ID="listfaq" runat="server">
                            <ItemTemplate>
                                <div class="accordion-item mb-3 border-0 shadow-sm">
                                    <h2 class="accordion-header" id="headingOne">
                                        <button class="accordion-button collapsed" 
                                                type="button" 
                                                data-bs-toggle="collapse" 
                                                data-bs-target="#collapse<%# Eval("ID") %>" 
                                                aria-expanded="false" 
                                                aria-controls="collapse<%# Eval("ID") %>">
                                            <strong style="color:#F26B5F;">Q :</strong>&nbsp;<%# Eval("NMCAT") %>
                                        </button>
                                    </h2>
                                    <div id="collapse<%# Eval("ID") %>" 
                                         class="accordion-collapse collapse" 
                                         aria-labelledby="headingOne" 
                                         data-bs-parent="#accordionExample">
                                        <div class="accordion-body">
                                            <strong style="color:#50B280;">R :</strong> <%# Eval("DESCRPITCAT") %>
                                        </div>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:ListView>
                    </div>
                </div>
            </div>

            <div class="col-xl-6 wow fadeInRight" data-wow-delay="0.4s">
                <img src="images/1.gif" runat="server" id="sectabout1" 
                     class="img-fluid w-100 rounded shadow-sm" 
                     alt="">
            </div>
        </div>
    </div>
</div>
<!-- FAQ END -->
    <!-- FAQs End -->

</asp:Content>

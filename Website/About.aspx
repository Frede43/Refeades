<%@ Page Title="" Language="C#" MasterPageFile="~/PageMaster.Master" AutoEventWireup="true" CodeBehind="about.aspx.cs" Inherits="Website.about" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!-- HEADER START -->
    <div class="container-fluid bg-breadcrumb"
        style="background-image: url('images/1.gif'); background-size: cover; background-position: center;"
        runat="server" id="sectabout">
        <div class="container text-center py-5" style="max-width: 900px;">
            <h4 class="text-white display-4 mb-4 wow fadeInDown" data-wow-delay="0.1s" runat="server" id="txtaboute">About Our Organization
            </h4>
            <ol class="breadcrumb d-flex justify-content-center mb-0 wow fadeInDown" data-wow-delay="0.3s">
                <li class="breadcrumb-item"><a href="home.aspx">Home</a></li>
                <li class="breadcrumb-item active text-white">About</li>
            </ol>
        </div>
    </div>
    <!-- HEADER END -->

    <!-- About Start -->
    <div class="container-fluid pt-6 pb-6">
        <div class="container">
            <div class="row g-5">
                <div class="col-lg-6 wow fadeIn" data-wow-delay="0.1s">
                    <div class="about-img">
                        <img class="img-fluid w-100" src="img/about.jpg" runat="server" id="imgamb">
                    </div>
                </div>
                <div class="col-lg-6 wow fadeIn" data-wow-delay="0.5s">
                    <h1 class="display-6 text-uppercase mb-4" runat="server" id="txtnmamb">Ultimate Welding and Quality Metal Solutions</h1>
                    <p class="mb-4" runat="server" id="txtprofilamb">
                        Lorem ipsum dolor sit amet, consectetur adipiscing elit. Curabitur tellus augue,
                   iaculis id elit eget, ultrices pulvinar tortor. Quisque vel lorem porttitor, malesuada arcu
                   quis, fringilla risus. Pellentesque eu consequat augue.
                    </p>
                    <div class="row g-5 mb-4">

                        <div class="col-sm-6">
                            <div class="d-flex align-items-center">
                            </div>
                        </div>
                    </div>

                </div>
            </div>
        </div>
    </div>

    <!-- About End -->
    <!-- ABOUT START -->
    <div class="container-fluid bg-light about py-5">
        <div class="container py-5">
            <div class="row g-5">
                <!-- Bloc texte -->
                <div class="col-xl-12 wow fadeInLeft" data-wow-delay="0.2s">
                    <div class="about-item-content bg-white rounded shadow-sm p-5 h-100">
                        <h4 class="fw-bold" style="color: #50B280;">Learn More About</h4>


                        <h4 class="fw-bold" style="color: #F26B5F;">Brief History</h4>
                        <p runat="server" id="txt_historique" class="text-muted mb-4"></p>

                        <h4 class="fw-bold" style="color: #50B280;">Vision</h4>
                        <p runat="server" id="txtvision" class="text-muted mb-4"></p>

                        <h4 class="fw-bold" style="color: #F26B5F;">Missions</h4>
                        <asp:ListView ID="listmis" runat="server">
                            <ItemTemplate>
                                <p class="text-dark mb-2">
                                    <i class="fa fa-check-square text-primary me-3"></i>
                                    <%# Eval("NMSERV") %>
                                </p>
                            </ItemTemplate>
                        </asp:ListView>
                    </div>
                </div>

                <!-- Image et historique -->
                <div class="col-xl-12 wow fadeInRight" data-wow-delay="0.3s">
                    <div class="bg-white rounded shadow-sm p-5 h-100">
                        <div class="text-center mb-4">
                            <img src="images/13.jpeg" runat="server" id="txthistoire"
                                class="img-fluid rounded"
                                style="width: 100%; max-width: 1080px; height: 308px; object-fit: cover;"
                                alt="Our Story">
                        </div>

                        <h2 class="fw-bold mb-3" style="color: #50B280;">Our Story</h2>

                        <asp:ListView ID="listhistorique" runat="server">
                           <ItemTemplate>
    <div class='timeline-item <%# Container.DataItemIndex % 2 == 0 ? "left" : "right" %>'>

        <div class="timeline-card">

            <div class="timeline-step">
                <%# Container.DataItemIndex + 1 %>
            </div>

            <h5><%# Eval("NMCAT") %></h5>
            <p><%# Eval("DESCRPITCAT") %></p>

        </div>

    </div>
</ItemTemplate>
                        </asp:ListView>

                        <hr class="my-4" style="border-color: #F26B5F;" />

                        <h4 class="fw-bold mb-3" style="color: #50B280;">Contact Information</h4>
                        <div class="bg-light rounded p-3">
                            <h5 class="mb-3 text-dark">To get in touch with us:</h5>
                            <p class="mb-1"><b>Email:</b> <span runat="server" id="txtemail"></span></p>
                            <p class="mb-3"><b>Phone:</b> <span runat="server" id="txtphone"></span></p>
                            <p runat="server" id="txtcoordonee" class="text-muted mb-3"></p>

                            <a class="btn rounded-pill py-3 px-5 text-white"
                                href="contactus.aspx"
                                style="background-color: #F26B5F;">Fill Out This Form</a>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <!-- ABOUT END -->


    <!-- FAQ START -->
    <div class="container-fluid faq-section bg-light py-5">
        <div class="container py-5">
            <div class="row g-5 align-items-center">
                <div class="col-xl-6 wow fadeInLeft" data-wow-delay="0.2s">
                    <div class="h-100">
                        <div class="mb-5">
                            <h4 class="fw-bold" style="color: #50B280;">Important Information (Question:Q/Answer:R)</h4>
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
                                                <strong style="color: #F26B5F;">Q :</strong>&nbsp;<%# Eval("NMCAT") %>
                                            </button>
                                        </h2>
                                        <div id="collapse<%# Eval("ID") %>"
                                            class="accordion-collapse collapse"
                                            aria-labelledby="headingOne"
                                            data-bs-parent="#accordionExample">
                                            <div class="accordion-body">
                                                <strong style="color: #50B280;">R :</strong> <%# Eval("DESCRPITCAT") %>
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
    <style>
       /* CONTAINER */
#listhistorique {
    position: relative;
    margin-top: 50px;
}

/* LIGNE CENTRALE PREMIUM */
#listhistorique::before {
    content: "";
    position: absolute;
    width: 6px;
    top: 0;
    bottom: 0;
    left: 50%;
    transform: translateX(-50%);
    background: #F26B5F; /* 🔴 rouge */
    border-radius: 10px;
    box-shadow: 0 0 10px rgba(242,107,95,0.6); /* glow rouge */
}

/* ITEM */
.timeline-item {
    position: relative;
    width: 50%;
    padding: 30px;
}

/* LEFT / RIGHT */
.timeline-item.left {
    left: 0;
}

.timeline-item.right {
    left: 50%;
}

/* CARD MODERNE */
.timeline-card {
    background: rgba(255,255,255,0.9);
    padding: 25px;
    border-radius: 15px;
    backdrop-filter: blur(8px);
    box-shadow: 0 10px 30px rgba(0,0,0,0.1);
    transition: 0.4s;
    position: relative;
}

/* HOVER */
.timeline-card:hover {
    transform: translateY(-8px) scale(1.02);
}

/* NUMERO */
.timeline-step {
    position: absolute;
    top: -15px;
    left: 20px;
    background: #F26B5F;
    color: #fff;
    padding: 6px 12px;
    border-radius: 20px;
    font-size: 12px;
    font-weight: bold;
}

/* TITRE */
.timeline-card h5 {
    color: #50B280;
    font-weight: bold;
    margin-top: 10px;
}

/* TEXTE */
.timeline-card p {
    color: #555;
}

/* POINT SUR LA LIGNE */
.timeline-item::after {
    content: "";
    position: absolute;
    top: 35px;
    width: 18px;
    height: 18px;
    background: #fff;
    border: 4px solid #50B280;
    border-radius: 50%;
    z-index: 2;
}

/* POSITION POINT */
.timeline-item.left::after {
    right: -9px;
}

.timeline-item.right::after {
    left: -9px;
}
@media (max-width: 768px) {

    #listhistorique::before {
        left: 15px;
    }

    .timeline-item {
        width: 100%;
        left: 0 !important;
        padding-left: 50px;
    }

    .timeline-item::after {
        left: 6px !important;
    }
}
    </style>
</asp:Content>

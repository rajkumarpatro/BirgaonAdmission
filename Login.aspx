<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="Login" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Admin Login</title>
    <!--[if lt IE 9]>
	<script src="https://oss.maxcdn.com/html5shiv/3.7.2/html5shiv.min.js"></script>
	<script src="https://oss.maxcdn.com/respond/1.4.2/respond.min.js"></script>
	<![endif]-->

    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0, user-scalable=0, minimal-ui" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="description" content="Shaheed Nandkumar Patel Shaskiya Mahavidyalaya has been a beacon of excellence in education, fostering intellectual growth, innovation, and character development." />
    <meta name="keywords" content="Shaheed Nandkumar Patel Shaskiya Mahavidyalaya Birgaon Raipur Chhattisgarh, शहीद नंदकुमार पटेल शासकीय महाविद्यालय बीरगांव रायपुर छत्तीसगढ़, snkp.ac.in, www.snkp.ac.in, 
    snkp, Shaheed Nandkumar Patel Govt College, Shaheed Nandkumar Patel Govt College in Raipur, Shaheed Nandkumar Patel Govt College Birgaon, Shaheed Nandkumar Patel Govt College in Birgaon, Shaheed Nandkumar Patel Govt College Birgaon in Raipur, Shaheed Nandkumar Patel, College Birgaon in Raipur, Govt College Birgaon in Raipur, Shaskiya Mahavidyalaya Birgaon, Shaskiya Mahavidyalaya, Shaskiya Mahavidyalaya Raipur, Shaskiya Mahavidyalaya Chhattisgarh, Govt College Raipur, Govt College Birgaon, University in Raipur, Chhattisgarh." />
    <meta name="author" content="Shaheed Nandkumar Patel Shaskiya Mahavidyalaya Birgaon, Raipur Chhattisgarh" />
    <link rel="icon" href="assets/images/favicon.ico" type="image/x-icon" />

<!-- vendor css -->
	<link rel="stylesheet" href="assets/css/style.css"/>

</head>
<body>
    <form id="form1" runat="server">

		<!-- [ auth-signin ] start -->
<div class="auth-wrapper">
	<div class="auth-content">
		<div class="card">
			<div class="row align-items-center text-center">
				<div class="col-md-12">
					<div class="card-body">
						<img src="assets/images/logo-blue.png" alt="" class="img-fluid mb-4">
						<h4 class="mb-3 f-w-400">Signin</h4>
						<div class="form-group fill">
							<label>User Name</label>
							<asp:TextBox ID="txt_user" runat="server" CssClass="form-control" ClientIDMode="Static"></asp:TextBox>
							<asp:RequiredFieldValidator ID="RequiredFieldValidator13" ForeColor="Red" runat="server" ErrorMessage="Please Enter User Name" ControlToValidate="txt_user" ValidationGroup="g1" Display="Dynamic" Text="Please Enter User Name"></asp:RequiredFieldValidator>
						</div>
						<div class="form-group fill">
							<label>Password</label>
							<asp:TextBox ID="txt_password" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
							<asp:RequiredFieldValidator ID="RequiredFieldValidator1" ForeColor="Red" runat="server" ErrorMessage="Please Enter Your Password" ControlToValidate="txt_password" ValidationGroup="g1" Display="Dynamic" Text="Please Enter Your Password"></asp:RequiredFieldValidator>
						</div>
						
						<asp:Button ID="btn_login" ValidationGroup="g1" runat="server" Text="Login" OnClick="btn_login_Click" class="btn btn-primary waves-effect waves-light m-r-30" />
						
					</div>
				</div>
			</div>
		</div>
	</div>
</div>
<!-- [ auth-signin ] end -->


    


<!--[if lt IE 9]>
<div class="ie-warning">
	<h1>Warning!!</h1>
	<p>You are using an outdated version of Internet Explorer, please upgrade <br/>to any of the following web browsers to access this website.</p>
	<div class="iew-container">
		<ul class="iew-download">
			<li>
				<a href="http://www.google.com/chrome/">
					<img src="assets/images/browser/chrome.png" alt="Chrome">
					<div>Chrome</div>
				</a>
			</li>
			<li>
				<a href="https://www.mozilla.org/en-US/firefox/new/">
					<img src="assets/images/browser/firefox.png" alt="Firefox">
					<div>Firefox</div>
				</a>
			</li>
			<li>
				<a href="http://www.opera.com">
					<img src="assets/images/browser/opera.png" alt="Opera">
					<div>Opera</div>
				</a>
			</li>
			<li>
				<a href="https://www.apple.com/safari/">
					<img src="assets/images/browser/safari.png" alt="Safari">
					<div>Safari</div>
				</a>
			</li>
			<li>
				<a href="http://windows.microsoft.com/en-us/internet-explorer/download-ie">
					<img src="assets/images/browser/ie.png" alt="">
					<div>IE (9 & above)</div>
				</a>
			</li>
		</ul>
	</div>
	<p>Sorry for the inconvenience!</p>
</div>
<![endif]-->

<!-- Required Js -->
<script src="assets/js/vendor-all.min.js"></script>
<script src="assets/js/plugins/bootstrap.min.js"></script>
<script src="assets/js/ripple.js"></script>
<script src="assets/js/pcoded.min.js"></script>
    </form>
</body>
</html>

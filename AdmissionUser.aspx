<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="AdmissionUser.aspx.cs" Inherits="AdmissionUser" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="pcoded-main-container">
        <div class="pcoded-content">
            <div class="page-wrapper">
                <div class="card">
                    <div class="card-body">
                        <!-- [ Main Content ] start -->
                        <div class="row">
                            <div class="col-sm-12">
                                <h5>User</h5>
                            </div>
                        </div>
                                <div class="row">    
                                     <div class="col-md-2">
                                        <div class="form-group fill"> 
                                            <label>Enter Name</label>
                                            <asp:Label runat="server" ID="lbl_id" Visible="false"></asp:Label>
                                             <asp:TextBox ID="txt_full_name" runat="server" class="form-control" placeholder="Please Enter Your FullName " ValidationGroup="g1"></asp:TextBox>
                                             <asp:RequiredFieldValidator ID="RequiredFieldValidator3" ForeColor="Red" runat="server" ErrorMessage="Please Enter Your FullName" ControlToValidate="txt_full_name" ValidationGroup="g1" Display="Dynamic" Text="*"></asp:RequiredFieldValidator>
                                            
                                        </div>
                                    </div>
                                    <div class="col-md-4">
                                        <div class="form-group fill">                                            
                                            <label>Enter Mobile Number</label>
                                            <asp:TextBox ID="txt_mobile_number" runat="server" class="form-control" placeholder="Please Enter Your Mobile Number " ValidationGroup="g1"></asp:TextBox>
                                             <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ForeColor="Red" runat="server" ErrorMessage="Please Enter Your Mobile Number" ControlToValidate="txt_mobile_number" ValidationGroup="g1" Display="Dynamic" Text="*"></asp:RequiredFieldValidator>
                                            
                                        </div>
                                    </div>
                                    <div class="col-md-2">
                                        <div class="form-group fill">                                            
                                            <label>Enter Email_ID</label>
                                            <asp:TextBox ID="txt_emailid" runat="server" class="form-control" placeholder="Please Enter Your Email Id " ValidationGroup="g1"></asp:TextBox>
                                             <asp:RequiredFieldValidator ID="RequiredFieldValidator5" ForeColor="Red" runat="server" ErrorMessage="Please Enter Your Email ID" ControlToValidate="txt_emailid" ValidationGroup="g1" Display="Dynamic" Text="*"></asp:RequiredFieldValidator>
                                            
                                        </div>
                                    </div>
                                    <div class="col-md-2">
                                        <div class="form-group fill">                                            
                                            <label>Enter Password</label>
                                            <asp:TextBox ID="txt_password" runat="server" class="form-control" placeholder="Please Enter Passowrd " ValidationGroup="g1"></asp:TextBox>
                                             <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ForeColor="Red" runat="server" ErrorMessage="Please Enter Password" ControlToValidate="txt_password" ValidationGroup="g1" Display="Dynamic" Text="*"></asp:RequiredFieldValidator>
                                            
                                        </div>
                                    </div>
                                    <div class="col-md-2">
                                        <div class="form-group fill">                                            
                                            <label>Enter User Type</label>
                                            <asp:DropDownList ID="ddl_user_type" runat="server" CssClass="form-control" ValidationGroup="g1">
                                                <asp:ListItem Value="Select User Type"></asp:ListItem>
                                                <asp:ListItem Value="User"></asp:ListItem>
                                                <asp:ListItem Value="Admin"></asp:ListItem>
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator6" ForeColor="Red" runat="server" ErrorMessage="Please Select User Type" ControlToValidate="ddl_user_type" ValidationGroup="g1" InitialValue="0" Display="Dynamic" Text="*"></asp:RequiredFieldValidator>
                                            
                                        </div>
                                    </div>
                                    <div class="col-md-2">
                                        <div class="form-group fill">                                            
                                            <label>Enter User Status</label>
                                            <asp:DropDownList ID="ddl_user_status" runat="server" CssClass="form-control" ValidationGroup="g1">
                                                <asp:ListItem Value="Select User Status"></asp:ListItem>
                                                <asp:ListItem Value="Active"></asp:ListItem>
                                                <asp:ListItem Value="Deactivated"></asp:ListItem>
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator7" ForeColor="Red" runat="server" ErrorMessage="Please Select User Type" ControlToValidate="ddl_user_status" ValidationGroup="g1" InitialValue="0" Display="Dynamic" Text="*"></asp:RequiredFieldValidator>
                                            
                                        </div>
                                    </div>
                                    <div class="col-md-2">
                                        <div class="form-group fill">
                                            <asp:Button ID="btn_submit"  runat="server" Text="Submit" CssClass="btn btn-success" OnClick="btn_submit_Click" ValidationGroup="g1" />&nbsp; &nbsp; &nbsp;
                                            <asp:Button ID="btn_edit" runat="server" Text="Update" CssClass="btn btn-success" OnClick="btn_edit_Click" />
                                        </div>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-md-3">
                                        <label class="text-capitalize font-weight-bold text-dark">
                                            Select Course<br />
                                        </label>
                                        <br />
                                        <asp:GridView runat="server" ID="gv_Course" AutoGenerateColumns="False" Width="300px" CssClass="table mb-0" DataKeyNames="CourseId">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Select">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chk_course" class="checkbox-inline" runat="server" Text="" Style="padding-bottom: 20px;"></asp:CheckBox>
                                                    </ItemTemplate>
                                                    <HeaderStyle HorizontalAlign="Left" />
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="CourseName" HeaderText="Course"></asp:BoundField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>      
                                    <div class="col-md-9">
                                         <label class="text-capitalize font-weight-bold text-dark">
                                            Exiting  Users<br />
                                        </label>
                                        <br />
                                        <div class="body table-responsive">
                                            <asp:GridView ID="gv_user" runat="server" Width="100%" AutoGenerateColumns="False" DataKeyNames="User_id,User_password,User_fullname,User_mobile,User_email,User_type,User_status" class="table table-hover">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="SN">
                                                        <ItemTemplate>
                                                            <%# Container.DataItemIndex + 1 %>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="User_fullname" HeaderText="Name" />
                                                    <asp:BoundField DataField="User_mobile" HeaderText="Mobile" />
                                                    <asp:BoundField DataField="User_email" HeaderText="Email" />
                                                    <asp:BoundField DataField="User_password" HeaderText="Password" />
                                                    <asp:BoundField DataField="User_type" HeaderText="User Type" />
                                                    <asp:BoundField DataField="User_status" HeaderText="User Status" />

                                                    <asp:TemplateField HeaderText="Edit" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:ImageButton ID="imgbtn_edit" runat="server" formnovalidate ImageUrl="~/Images/edit.png" Style="height: 16px" OnClick="imgbtn_edit_Click" />
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                </div>


                                <div class="row">
                                    <div class="col-md-12">
                                        
                                    </div>
                                </div>
    </div>
    </div>
                        </div>
                    </div>
                </div>
</asp:Content>


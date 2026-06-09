using Amazon.CDK;
using Amazon.CDK.AWS.EC2;
using Amazon.CDK.AWS.IAM;
using Constructs;

namespace LearnCdkWithDotnet
{
    public class LearnCdkWithDotnetStack : Stack
    {
        internal LearnCdkWithDotnetStack(Construct scope, string id, IStackProps props = null) : base(scope, id, props)
        {
            var vpc = new Vpc(this, "SampleVpc", new VpcProps
            {
                MaxAzs = 2,
                NatGateways = 0,
                SubnetConfiguration = new[]
                {
                    new SubnetConfiguration
                    {
                        Name = "Public",
                        SubnetType = SubnetType.PUBLIC,
                        CidrMask = 24,
                    },
                },
            });

            var instanceRole = new Role(this, "InstanceRole", new RoleProps
            {
                AssumedBy = new ServicePrincipal("ec2.amazonaws.com"),
                ManagedPolicies = new[]
                {
                    ManagedPolicy.FromAwsManagedPolicyName("AmazonSSMManagedInstanceCore"),
                },
            });

            var instance = new Instance_(this, "SmallEc2", new InstanceProps
            {
                Vpc = vpc,
                VpcSubnets = new SubnetSelection
                {
                    SubnetType = SubnetType.PUBLIC,
                },
                InstanceType = new InstanceType("t3.nano"),
                MachineImage = MachineImage.LatestAmazonLinux2023(),
                Role = instanceRole,
            });

            instance.AddUserData(
                "#!/bin/bash",
                "dnf update -y",
                "echo 'learn-cdk-with-dotnet' > /etc/motd"
            );

            Amazon.CDK.Tags.Of(instance).Add("Name", "learn-cdk-small-ec2");

            new CfnOutput(this, "InstanceId", new CfnOutputProps
            {
                Value = instance.InstanceId,
            });

            new CfnOutput(this, "PublicDnsName", new CfnOutputProps
            {
                Value = instance.InstancePublicDnsName,
            });
        }
    }
}

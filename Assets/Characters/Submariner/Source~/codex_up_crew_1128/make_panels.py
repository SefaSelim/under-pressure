"""Extract garment-only seams-free color panels from the supplied orthographic turnaround."""
from pathlib import Path
import numpy as np
from PIL import Image, ImageFilter
ROOT=Path(__file__).parent
import sys
REF=Path(sys.argv[1])
W,H=512,768
# (normalised distance down this garment, source thumbnail y, inside left/right silhouettes).
# Points deliberately route past the crossing harness, breathing tube, belt, border and sleeve badge.
fronttr=[(0,294,177,214),(.13,320,170,214),(.30,350,169,216),(.48,386,164,215),(.61,412,164,211),(.72,435,167,211),(.84,458,164,211),(.95,481,163,210),(1,489,173,203)]
backtr=[(0,878,625,660),(.13,901,618,664),(.30,932,610,660),(.48,966,610,659),(.61,993,608,656),(.72,1018,607,652),(.84,1043,604,653),(.95,1067,604,651),(1,1077,615,650)]
frontarm=[(0,168,160,167),(.08,178,152,166),(.22,198,144,166),(.39,218,134,161),(.53,238,121,154),(.70,252,114,149),(.86,266,110,137),(.98,279,109,127),(1,281,110,125)]
backarm=[(0,751,595,607),(.12,767,590,610),(.29,787,581,600),(.46,808,574,591),(.57,822,568,590),(.72,843,562,583),(.87,860,559,576),(1,875,559,575)]
# Use right-of-body boundary from the no-hose half of the jacket. Column mirroring and
# wide-scale de-lighting preserve the central closure and straps as modeled details.
frontjack=[(0,160,194,204),(.08,170,193,214),(.19,186,193,216),(.34,204,188,216),(.50,221,185,216),(.63,236,184,216),(.78,253,180,214),(.91,268,181,214),(1,276,183,215)]
# Lower back below the X junction; the upper back source is a short shoulder-blade strip.
# Both rows stay on the same side of the diagonal webbing.
backjack=[(0,791,668,673),(.12,797,662,673),(.25,804,653,672),(.39,811,649,671),(.52,820,640,671),(.65,828,632,671),(.80,841,623,671),(.93,851,623,671),(1,855,628,671)]

def sample_rows(im,rows):
    rows=np.asarray(rows);v=np.linspace(0,1,H);u=np.linspace(0,1,W//2)
    yy=np.interp(v,rows[:,0],rows[:,1])[:,None]
    xl=np.interp(v,rows[:,0],rows[:,2])[:,None];xr=np.interp(v,rows[:,0],rows[:,3])[:,None]
    x=(xl+(xr-xl)*u)*im.shape[1]/900;y=yy*im.shape[1]/900
    # Bilinear interpolation retains the large angled folds without creating new stamp edges.
    xi=x.astype(int);yi=y.astype(int);fx=(x-xi)[:,:,None];fy=(y-yi)[:,:,None]
    return ((1-fx)*(1-fy)*im[yi,xi]+fx*(1-fy)*im[yi,xi+1]+(1-fx)*fy*im[yi+1,xi]+fx*fy*im[yi+1,xi+1])

def finish(raw,key):
    raw=np.asarray(raw,dtype=np.float32)
    lum=raw@np.array([.299,.59,.111])
    blur=np.asarray(Image.fromarray(lum.astype(np.uint8)).filter(ImageFilter.GaussianBlur(32)),dtype=float)
    # Separate studio exposure (large radii) from the local shadow and high wax ridge.
    # The jacket panel occupies a narrow sliver in the drawing; preserve a little more of the broad signal.
    shadow=(lum-np.median(lum))*.49+(lum-blur)*.58
    strength=1.03 if key=='jacket' else 1.00
    shadow=np.clip(shadow*strength,-53,57)
    warmth=np.clip((raw[:,:,0]-raw[:,:,2]) - np.median(raw[:,:,0]-raw[:,:,2]),-28,28)*.21
    base=np.array([108,99,65])
    return np.clip(base+shadow[:,:,None]*[.97,1,.80]+warmth[:,:,None]*[.8,.16,-.8],12,225)

def make():
    im=np.asarray(Image.open(REF).convert('RGB'),dtype=float)
    out=np.zeros((H,W*3,3),np.uint8)
    for i,(name,fr,ba) in enumerate([('jacket',frontjack,backjack),('sleeve',frontarm,backarm),('trouser',fronttr,backtr)]):
        front,back=finish(sample_rows(im,fr),name),finish(sample_rows(im,ba),name)
        # The front panel's photograph was sampled on the wearer's right. Use a reflected
        # alternate for its other half for the jacket alone, avoiding the central storm flap.
        if name=='jacket':
            center=np.arange(W//2)
            sample=np.interp(center,[0,119,255],[4,142,240]).astype(int)
            front=front[:,sample,:]
        back=back[:,::-1,:]
        # Smooth only a thin allowance at the flank so the front and back halves join.
        for crop,a,b in ((front,back[:,-1,:],back[:,0,:]),(back,front[:,-1,:],front[:,0,:])):
            for j in range(12):
                factor=(j+1)/13
                crop[:,j,:]=crop[:,j,:]*factor+a*(1-factor)
                crop[:,-j-1,:]=crop[:,-j-1,:]*factor+b*(1-factor)
        out[:,i*W:(i+1)*W,:]=np.uint8(np.concatenate([front,back],axis=1).round())
    Image.fromarray(out).save(ROOT/'CrewClothPanels.png',compress_level=8)
if __name__=='__main__':make()

